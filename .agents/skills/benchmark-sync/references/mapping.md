# C# ↔ C++ 벤치마크 대응 상세표

## FindById 카테고리 (int 키)

| C# 메서드 | C++ 함수 | 자료구조 | 알고리즘 | 복잡도 |
| --- | --- | --- | --- | --- |
| `List_FindById` (Baseline) | `FindById_Vector_Linear` | `List<T>` / `std::vector` | 선형 탐색 (`find_if`) | O(n) |
| `Dictionary_FindById` | `FindById_UnorderedMap` | `Dictionary<K,V>` / `std::unordered_map` | 해시 조회 | O(1) |
| `SortedArray_BinarySearch_FindById` | `FindById_SortedVector_BinarySearch` | sorted array / sorted `std::vector` | 이진 탐색 (`lower_bound`) | O(log n) |
| `SortedList_FindById` | ~~`FindById_Map`~~ **C++ 제외** | `SortedList<K,V>` / `std::map` | 레드-블랙 트리 | O(log n) |

## FindById_String 카테고리 (string 키)

키 타입만 `string`으로 변경, 나머지 조건 동일. 동일 seed(42) 셔플 → int 키와 접근 패턴 동일, 공정 비교 가능.

| C# 메서드 | C++ 함수 | 비고 |
| --- | --- | --- |
| `List_FindByStringId` (Baseline) | `FindById_Vector_Linear_String` | string 선형 탐색 |
| `Dictionary_FindByStringId` | `FindById_UnorderedMap_String` | string 해시 조회 |
| `SortedArray_BinarySearch_FindByStringId` | `FindById_SortedVector_BinarySearch_String` | string 이진 탐색 |
| `SortedList_FindByStringId` | **C++ 제외** | std::map 제외 원칙과 동일 |

### string 키 포맷

- **C#**: `$"{i * 10:D5}"` → `"00000"`, `"00010"`, `"00020"`, ..., `"09990"`
- **C++**: `snprintf "%05d"` → 동일 포맷
- 제로패딩 → 사전 순서 = 수치 순서 (BinarySearch 정렬 조건 충족)

### C++ EntityStr 별도 사용 이유

`Entity` 구조체에 `std::string sid` 필드를 추가하면 struct 크기가 24B+ 증가해 기존 FindById(int) 벤치마크의 캐시 특성이 변질됨. `EntityStr`을 분리하여 두 카테고리 모두 독립적으로 측정.

## Memory 카테고리

| C# 메서드 | C++ | 비고 |
| --- | --- | --- |
| `Array_Memory` (Baseline) | **C++ 제외** | C++은 힙 할당량 자동 측정 불가 |
| `List_Memory` | **C++ 제외** | 동일 이유 |
| `HashSet_Memory` | **C++ 제외** | 동일 이유 |
| `Dictionary_Memory` | **C++ 제외** | 동일 이유 |

## C++ 전용 제외 항목

기본 원칙은 C# ↔ C++ 동기화이나, 아래 항목은 C++에서 의도적으로 제외한다.

| 항목 | 제외 이유 |
| --- | --- |
| `FindById_Map` / `FindById_Map_String` (`std::map`) | 레드-블랙 트리 오버헤드로 실용성 낮음 |
| Memory 카테고리 전체 | BenchmarkDotNet의 `[MemoryDiagnoser]`에 해당하는 힙 할당량 자동 측정이 Google Benchmark에 없음 |

## 왜곡 방지 설계

| 항목 | 방법 |
| --- | --- |
| Branch Prediction 왜곡 | 탐색 키를 Fisher-Yates 셔플 (seed 42 고정) |
| 순차 캐시 편향 | 삽입 순서 ≠ 탐색 순서 (셔플로 분리) |
| DCE(Dead Code Elimination) 위험 | 셔플로 마지막 결과값 예측 불가 → JIT 제거 차단 |
| int/string 비교 공정성 | 동일 seed(42) 셔플 → 접근 패턴 동일 |

## 언어별 구현 차이

### Entity 타입
- **C#**: `class Entity` — 참조 타입, 힙 할당. `int Id`, `string SId`, `int Value`
- **C++**: `struct Entity` — 값 타입, `int id`, `int value` (int 키 전용)
- **C++**: `struct EntityStr` — 값 타입, `std::string sid`, `int value` (string 키 전용)

### BinarySearch 구현
- **C#**: 직접 구현한 이진 탐색 루프 (`lo/hi/mid`), string은 `string.Compare(..., Ordinal)`
- **C++**: `std::lower_bound` with lambda comparator (동일한 O(log n))

## N 파라미터

`5, 10, 100, 1000` (N=1 제외 — N=1은 셔플 효과 없음)

- **C#**: `[Params(5, 10, 100, 1_000)]`
- **C++**: `REGISTER_N` 매크로 (N값별 인터리빙 등록)

## Suite / 클래스 등록

| | C# (`Program.cs`) | C++ (`main.cpp`) |
| --- | --- | --- |
| 등록 방식 | `benchmarks[]` 배열에 `(Name, typeof(Class))` | `kSuites[]` 배열에 `{name, filter}` |
| 현재 항목 | `"List vs Dictionary (FindById + Container Memory)"` | `"Vector vs UnorderedMap vs BinarySearch (FindById)"` |
| 현재 필터 | — (클래스 전체 실행) | `"FindById_"` (int + string 양쪽 매칭) |
