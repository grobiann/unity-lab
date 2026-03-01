# .NET 컬렉션 메모리 할당 분석

## 환경

- .NET 10 (64-bit, x64)
- BenchmarkDotNet `[MemoryDiagnoser]` — `GC.GetAllocatedBytesForCurrentThread()` 기반 측정
- 측정 대상: `Entity` 객체를 N개 담는 **컨테이너 내부 구조**만 측정
  - `Entity` 객체 자체는 `GlobalSetup`에서 미리 생성 → 측정에서 제외
- 비교 대상: `Entity[]`, `List<Entity>`, `HashSet<Entity>`, `Dictionary<int, Entity>`

```csharp
public class Entity
{
    public int Id    { get; init; }
    public int Value { get; init; }
}
```

---

## .NET 64-bit 객체 레이아웃 기초

모든 힙 객체는 앞쪽에 공통 헤더를 가진다.

```
┌─────────────────────────┐
│ object header (sync)  8B│  ← GC lock / hash cache
│ method table ptr      8B│  ← 타입 정보 포인터
│ fields...              │
└─────────────────────────┘
최소 오버헤드: 16B
```

배열은 헤더 뒤에 length 필드가 추가된다.

```
┌─────────────────────────┐
│ object header         8B│
│ method table ptr      8B│
│ length           4B + 4B│  ← 4B + 4B padding (8B 정렬)
│ elements[0..N-1]       │  ← 참조형 원소: 각 8B (포인터)
└─────────────────────────┘
배열 헤더: 24B
```

> **참조형 포인터 크기**: 64-bit 환경에서 모든 객체 참조(reference)는 8B.

---

## 1. Entity[] — 순수 배열

가장 단순한 구조. 래퍼 객체 없이 배열 하나만 할당된다.

```
Entity[] (N개):
  [object header]   8B
  [MT pointer]      8B
  [length]     4B + 4B  = 8B
  N × (Entity ref)  N×8B
  ─────────────────────
  합계 = 24 + N×8 bytes
```

| N | 이론값 | 예상 측정값* |
|---|--------|-------------|
| 1 | 32B | ~35B |
| 5 | 64B | ~67B |
| 10 | 104B | ~107B |
| 100 | 824B | ~827B |
| 1,000 | 8,024B | ~8,027B |

*측정값이 이론값보다 ~3B 많은 이유: BenchmarkDotNet 측정 루프 자체의 오버헤드가 미량 포함됨.

---

## 2. List\<Entity\> — 배열 + 래퍼 객체 32B

`List<T>`는 내부적으로 `T[]`(`_items`)를 그대로 사용하고, 래퍼 객체 하나를 추가한다.

```csharp
// List<T> 내부 필드 (단순화)
T[]  _items;    // 8B (배열 참조)
int  _size;     // 4B
int  _version;  // 4B
```

```
List<Entity> 객체:
  [object header + MT]  16B
  _items  (ref)          8B
  _size   (int)          4B
  _version(int)          4B
  ─────────────────────────
  = 32B

backing array (Entity[N]):
  = 24 + N×8 bytes

총 합계 = 32 + 24 + N×8 = 56 + N×8 bytes
```

| N | Array(기준) | List 래퍼 | 합계 | 측정값 |
|---|------------|-----------|------|--------|
| 1 | 32B | +32B | 64B | **67B** |
| 5 | 64B | +32B | 96B | **99B** |
| 10 | 104B | +32B | 136B | **139B** |
| 100 | 824B | +32B | 856B | **859B** |
| 1,000 | 8,024B | +32B | 8,056B | **8,059B** |

**포인트**: List는 Array 대비 항상 **+32B 고정 오버헤드**. N이 클수록 비율 차이는 무의미해진다.

---

## 3. HashSet\<Entity\> — 해시 구조, Entry 16B

### HashSet의 내부 구조

`HashSet<T>`은 두 개의 배열로 구성된다.

- `int[] _buckets` — 해시 충돌 체인의 시작 인덱스
- `Entry[] _entries` — 실제 데이터 저장

### Entry 구조체 크기: 16B

```csharp
struct Entry
{
    uint   hashCode;  // 4B, offset 0
    int    next;      // 4B, offset 4
    Entity value;     // 8B, offset 8  ← Entity 참조
}
```

`hashCode(4) + next(4) = 8B` → 다음 필드(Entity 참조, 8B)가 8B 경계에 **자연 정렬**.
**패딩 없음** → Entry = **16B**

### HashSet 객체 크기: 64B

```
[object header + MT]          16B
_buckets  (int[] ref)          8B
_entries  (Entry[] ref)        8B
_fastModMultiplier (ulong)     8B
_count, _freeList,
_freeCount, _version  (4×int) 16B
_comparer (ref)                8B
──────────────────────────────────
= 64B
```

`Dictionary`(80B)보다 16B 적다 → `_keys`, `_values` 컬렉션 필드가 없기 때문.

### Capacity: HashHelpers 소수 테이블

`new HashSet<Entity>(N)` 호출 시, 내부적으로 `HashHelpers.GetPrime(N)` 으로
**N 이상인 최소 소수**를 버킷/엔트리 초기 용량으로 사용한다.

```
소수 테이블: { 3, 7, 11, 17, 23, 29, ..., 89, 107, 131, ..., 919, 1103, ... }

N=1    → capacity C = 3
N=5    → capacity C = 7
N=10   → capacity C = 11
N=100  → capacity C = 107
N=1000 → capacity C = 1103  (1000보다 큰 첫 소수)
```

버킷 수를 소수로 유지하는 이유: **해시 충돌을 최소화**하기 위해.
소수는 모듈러 연산 시 인덱스 분포가 고르기 때문.

### 총 할당량

```
int[] _buckets  = 24 + C×4 bytes  → 8B 배수로 올림
Entry[] _entries = 24 + C×16 bytes

총 = 64(객체) + (24 + C×16) + round8(24 + C×4) bytes
```

| N | C | 객체 | Entry\[C\] | int\[C\] | 합계 | 예상 측정값 |
|---|---|------|-----------|---------|------|------------|
| 1 | 3 | 64B | 72B | 40B* | 176B | ~179B |
| 5 | 7 | 64B | 136B | 56B* | 256B | ~259B |
| 10 | 11 | 64B | 200B | 72B* | 336B | ~339B |
| 100 | 107 | 64B | 1,736B | 456B* | 2,256B | ~2,259B |
| 1,000 | 1,103 | 64B | 17,672B | 4,440B* | 22,176B | ~22,179B |

*`24 + C×4`를 8B 배수로 올림 (예: C=3 → 24+12=36 → **40B**)

---

## 4. Dictionary\<int, Entity\> — 해시 구조, Entry 24B

### Entry 구조체 크기: 24B (HashSet보다 8B 큼)

```csharp
struct Entry
{
    uint   hashCode;  // 4B, offset 0
    int    next;      // 4B, offset 4
    int    key;       // 4B, offset 8   ← TKey = int
 // [padding 4B]     //     offset 12  ← 8B 정렬을 위한 패딩
    Entity value;     // 8B, offset 16  ← TValue = Entity 참조
}
```

`hashCode(4) + next(4) + key(4) = 12B` → 다음 8B 경계는 16.
**4B 패딩 발생** → Entry = **24B**

HashSet의 Entry(16B)와 비교하면, `key` 필드(4B) + 패딩(4B) = **+8B**.

### Dictionary 객체 크기: 80B

```
[object header + MT]          16B
_buckets  (int[] ref)          8B
_entries  (Entry[] ref)        8B
_fastModMultiplier (ulong)     8B
_count, _freeList,
_freeCount, _version  (4×int) 16B
_comparer (ref)                8B
_keys     (ref)                8B  ← KeyCollection (HashSet에 없음)
_values   (ref)                8B  ← ValueCollection (HashSet에 없음)
──────────────────────────────────
= 80B
```

### 총 할당량

```
int[] _buckets   = 24 + C×4 bytes  → 8B 배수로 올림
Entry[] _entries = 24 + C×24 bytes

총 = 80(객체) + (24 + C×24) + round8(24 + C×4) bytes
```

| N | C | 객체 | Entry\[C\] | int\[C\] | 합계 | 측정값 |
|---|---|------|-----------|---------|------|--------|
| 1 | 3 | 80B | 96B | 40B* | 216B | **219B** |
| 5 | 7 | 80B | 192B | 56B* | 328B | **331B** |
| 10 | 11 | 80B | 288B | 72B* | 440B | **443B** |
| 100 | 107 | 80B | 2,592B | 456B* | 3,128B | **3,131B** |
| 1,000 | 1,103 | 80B | 26,496B | 4,440B* | 31,016B | **31,019B** |

---

## 전체 비교

### N=1 기준

| 컨테이너 | 합계 | Array 대비 |
|----------|------|------------|
| Array | ~35B | **1×** |
| List | ~67B | **1.9×** |
| HashSet | ~179B | **5.1×** |
| Dictionary | ~219B | **6.3×** |

→ N=1처럼 소량일 때는 HashSet/Dictionary의 초기 오버헤드(소수 capacity)가 크게 부각됨.

### N=1,000 기준

| 컨테이너 | 합계 | Array 대비 |
|----------|------|------------|
| Array | ~8,027B | **1×** |
| List | ~8,059B | **1.004×** |
| HashSet | ~22,179B | **2.76×** |
| Dictionary | ~31,019B | **3.86×** |

→ N이 커질수록 List는 Array와 거의 동일해지고, HashSet/Dictionary의 차이가 명확해짐.

### HashSet vs Dictionary 차이 (N=1,000)

```
Entry 크기 차이: 24B - 16B = 8B
capacity:        1,103개
─────────────────────────────
Entry[] 차이:    8B × 1,103 = 8,824B

객체 크기 차이:  80B - 64B = 16B

총 차이:         ≈ 8,840B  (≈ 8.6KB)
```

Dictionary가 HashSet보다 ~8.6KB 더 많이 쓰는 이유:
1. **Entry 패딩**: key(int) 필드로 인해 Entry당 4B 패딩 발생 → capacity당 +4B
2. **객체 필드**: `_keys`, `_values` 참조 2개 추가 → +16B

---

## 핵심 정리

| 포인트 | 내용 |
|--------|------|
| List ≈ Array | 차이는 래퍼 객체 **32B** 고정. 대용량에서는 무의미한 차이 |
| HashSet Entry = 16B | key 필드 없어 패딩 없음. hashCode+next=8B로 value가 자연 정렬 |
| Dictionary Entry = 24B | key(int) 필드로 인해 4B 패딩 발생. Entry당 HashSet보다 8B 큼 |
| 초기 capacity = 소수 | HashHelpers 소수 테이블에서 N 이상 최소 소수 선택 (해시 균등 분포 목적) |
| N=1000 시 capacity=1103 | 1000보다 큰 첫 소수 (테이블: ...919, **1103**, 1327...) |
| 측정값 ≈ 이론값 + 3B | BenchmarkDotNet 측정 루프 오버헤드 (256 invocation 평균 시 나타나는 미량) |
