# Performance Benchmark Specification

C# (BenchmarkDotNet) 와 C++ (Google Benchmark) 는 **항상 동일한 벤치마크 항목**을 구현해야 한다.
새 벤치마크를 추가하거나 수정할 때는 이 문서를 먼저 업데이트하고 두 언어 모두에 반영한다.

---

## 공통 규칙

| 항목 | 값 |
|------|-----|
| N 값 | 1, 5, 10, 100, 1000 |
| N=1~10 목적 | List/Vector ↔ Dictionary/UnorderedMap 성능 교차점(crossover) 탐색 |
| N=100, 1000 목적 | 전체 범위에서의 성능 차이 확인 |
| 실행 방법 | 인자 없음 → 번호 선택 메뉴 출력 / 인자 있음 → 바로 실행 |
| 반복 횟수 | C#: `[SimpleJob(RunStrategy.ColdStart, warmupCount: 1, iterationCount: 3)]` (Pilot 없음, Warmup 1회, 측정 3회) / C++: Google Benchmark 자동 |

---

## 벤치마크 목록

### 1. List vs Dictionary / Vector vs UnorderedMap

**목적:** N개의 Entity 컬렉션에서 Id로 객체를 찾아 반환할 때 List vs Dictionary 성능 교차점 탐색

**시나리오:** 0~N-1 전체 Id를 순회하며 각 Id에 해당하는 Entity를 반환 (평균 탐색 비용 측정)

| 카테고리 | C# | C++ | 설명 |
|----------|-----|-----|------|
| FindById | `List_FindById` vs `Dictionary_FindById` | `ListVsMap_Vector_FindById` vs `ListVsMap_Map_FindById` | Id로 Entity 검색 반환 (List: O(n), Dict: O(1)) |

**기준(Baseline):** List / Vector
**C++ 추가 정보:** `Complexity()` 적용하여 O(n) vs O(1) 자동 검증

---

## 새 벤치마크 추가 절차

1. **이 문서** 에 섹션 추가 (번호, 이름, 목적, 카테고리 표)
2. **C#**: `PerformanceTests/CSharp/Benchmarks/` 에 `.cs` 파일 추가
   - `[ShortRunJob]`, `[Params(1,2,...,10,100,1000)]` 적용
3. **C++**: `PerformanceTests/CPP/benchmarks/` 에 `.cpp` 파일 추가
   - `->Apply(ApplyNValues)` 헬퍼 사용
4. **메뉴 등록**:
   - C#: `Program.cs` 의 `benchmarks` 배열에 `(이름, typeof(클래스))` 추가
   - C++: `main.cpp` 의 `kSuites` 배열에 `{이름, 필터_prefix}` 추가
5. **C++ 빌드**: `CMakeLists.txt` 의 `add_executable` 에 새 `.cpp` 파일 추가

---

## 실행 방법

```bash
# C# 벤치마크
./PerformanceTests/run_csharp.sh        # 메뉴 선택
./PerformanceTests/run_csharp.sh 1      # 1번 바로 실행

# C++ 벤치마크
./PerformanceTests/run_cpp.sh           # 메뉴 선택
./PerformanceTests/run_cpp.sh 1         # 1번 바로 실행
```
