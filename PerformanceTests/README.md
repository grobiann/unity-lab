# Performance Tests - C#/C++ Benchmark Suite

C#과 C++ 간의 성능 비교를 위한 벤치마크 스위트입니다.

## 📋 벤치마크 목록 (C# 기준)

### 1. **ListVsDictionaryBenchmark.cs** - FindById 성능 비교
```csharp
[Params(1, 5, 10, 50, 100)]
public int Size { get; set; }  // 데이터 구조 크기

const int N = 1000;  // 각 테스트당 검색 횟수
```

**테스트 항목:**
- `Array_FindById()` - List<Entity> + 선형 검색 (O(n))
- `Dictionary_FindById()` - Dictionary<int, Entity> + 해시 검색 (O(1))
- `SortedArray_BinarySearch_FindById()` - 정렬된 배열 + 이진 검색 (O(log n))

**결과 해석:**
- **작은 Size (1-10)**: Array가 더 빠를 수 있음 (메모리 지역성)
- **큰 Size (50+)**: Dictionary > SortedArray > Array (해시 vs 이진 vs 선형)

---

### 2. **ContainerMemoryBenchmark.cs** - 메모리 오버헤드 비교
```csharp
[Params(10, 100, 1000, 10000)]
public int ElementCount { get; set; }  // 원소 개수
```

**테스트 항목:**
- `Array_Memory()` - Entity[] 메모리 사용량
- `List_Memory()` - List<Entity> 메모리 사용량
- `Dictionary_Memory()` - Dictionary<int, Entity> 메모리 사용량
- `HashSet_Memory()` - HashSet<Entity> 메모리 사용량

**결과 해석:**
- Array < List < Dictionary < HashSet
- Dictionary 오버헤드: 약 80-100% (해시 테이블 유지)

---

## 🔄 C++ 동기화

### 대응 파일
```
C#                                C++
ListVsDictionaryBenchmark.cs ←→ list_vs_map_benchmark.cpp
ContainerMemoryBenchmark.cs  ←→ (TODO)
```

### 변수명 통일
| 역할 | C# | C++ |
|------|----|----|
| 데이터 구조 크기 | `Size` [Params] | `Size` (state.range(0)) |
| 반복 횟수 | `const int N` | `const int N` |
| 검색 키 배열 | `int[] searchKeys` | `vector<int> searchKeys` |

---

## 📊 실행 방법

### C# 벤치마크 실행
```bash
cd PerformanceTests/CSharp
dotnet run -c Release -- --job short
```

### C++ 벤치마크 실행
```bash
cd PerformanceTests/CPP
mkdir build && cd build
cmake -DCMAKE_BUILD_TYPE=Release ..
cmake --build .
./benchmark 1  # 또는 대화형 모드
```

---

## 🎯 주요 최적화 기법

### C# 성능 최적화
- **포인터 고정**: `fixed (Entity* ptr = array)`
- **구조체 사용**: `struct Entity` (참조 vs 값 타입)
- **메모리 풀**: 할당 회피

### C++ 성능 최적화
- **포인터 기반 접근**: 배열 인덱싱 오버헤드 제거
- **데이터 캐시**: Setup 단계에서 검색 키 사전 계산
- **Iterations(1)**: Google Benchmark 중복 반복 제거

---

## 📈 예상 결과

### ListVsDictionaryBenchmark 결과 예상

| Size | Array (O(n)) | Dictionary (O(1)) | SortedArray (O(log n)) |
|------|-------------|-------------------|----------------------|
| 1 | ~10 ns | ~50 ns | ~30 ns |
| 10 | ~50 ns | ~60 ns | ~35 ns |
| 100 | ~500 ns | ~65 ns | ~40 ns |
| 1000 | ~5000 ns | ~70 ns | ~45 ns |
| 10000 | ~50000 ns | ~75 ns | ~50 ns |

**Key Insight**: Dictionary는 Size에 무관하게 O(1) 성능 유지

---

## 🔍 추가 정보

### 데이터 생성 전략
```csharp
// 동일한 난수 시드로 일관성 유지
var rng = new Random(seed: 42);
var entities = Enumerable.Range(0, Size)
    .Select(i => new Entity { Id = rng.Next(), Value = rng.Next() })
    .ToArray();

// 검색 키: entities의 실제 ID 사용 (모든 검색이 히트)
int[] searchKeys = Enumerable.Range(0, N)
    .Select(i => entities[rng.Next(Size)].Id)
    .ToArray();
```

### BenchmarkDotNet 설정
- **Job**: ShortRun (대략 3초)
- **Toolchain**: 기본 (.NET SDK)
- **GC**: 기본 (Server GC, concurrent)

---

## 📝 추가 벤치마크 추가 시

1. **C# 작성** (`PerformanceTests/CSharp/Benchmarks/`)
2. **BenchmarkSuiteAttribute 적용**
   ```csharp
   [BenchmarkSuite("My Benchmark")]
   public class MyBenchmark { ... }
   ```
3. **C++ 동기화** (`PerformanceTests/CPP/benchmarks/`)
4. **이 README 업데이트**

---

**Last Updated**: 2025-03-02
**Status**: Active Development
