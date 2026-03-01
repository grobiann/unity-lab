#include <benchmark/benchmark.h>

#include <algorithm>
#include <unordered_map>
#include <vector>

/*
 * std::vector<Entity>  vs  std::unordered_map<int,Entity> 성능 비교
 *
 * C# 대응:
 *   std::vector<Entity>              ≈  List<Entity>
 *   std::unordered_map<int,Entity>   ≈  Dictionary<int,Entity>
 *
 * 시나리오: N개의 Entity 컬렉션에서 id로 특정 객체를 찾아 반환
 *   - vector        : 전체를 순회하며 id 비교 → O(n)
 *   - unordered_map : id를 키로 해시 조회    → O(1)
 *
 * → SPEC.md 참조
 */

struct Entity
{
    int id;
    int value;
};

// ─────────────────────────────────────────────────────────
// Id로 Entity 검색
//    vector        : std::find_if → O(n) 선형 탐색
//    unordered_map : find         → O(1) 해시 조회
// ─────────────────────────────────────────────────────────

// Id로 Entity를 찾아 반환 - 0~N-1 전체 Id 순회하여 평균 탐색 비용 측정
static void ListVsMap_Vector_FindById(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::vector<Entity> vec;
    vec.reserve(N);
    for (int i = 0; i < N; ++i)
        vec.push_back({i, i * 2});

    for (auto _ : state)
    {
        for (int i = 0; i < N; ++i)
        {
            auto it = std::find_if(vec.begin(), vec.end(),
                                   [i](const Entity& e) { return e.id == i; });
            benchmark::DoNotOptimize(it);
        }
    }
}

static void ListVsMap_Map_FindById(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::unordered_map<int, Entity> map;
    map.reserve(N);
    for (int i = 0; i < N; ++i)
        map[i] = {i, i * 2};

    for (auto _ : state)
    {
        for (int i = 0; i < N; ++i)
        {
            auto it = map.find(i);
            benchmark::DoNotOptimize(it);
        }
    }
}

// N값별로 Vector/Map 쌍을 번갈아 등록 → 출력 시 같은 N끼리 나란히 표시
BENCHMARK(ListVsMap_Vector_FindById)->Arg(1);
BENCHMARK(ListVsMap_Map_FindById)   ->Arg(1);
BENCHMARK(ListVsMap_Vector_FindById)->Arg(5);
BENCHMARK(ListVsMap_Map_FindById)   ->Arg(5);
BENCHMARK(ListVsMap_Vector_FindById)->Arg(10);
BENCHMARK(ListVsMap_Map_FindById)   ->Arg(10);
BENCHMARK(ListVsMap_Vector_FindById)->Arg(100);
BENCHMARK(ListVsMap_Map_FindById)   ->Arg(100);
BENCHMARK(ListVsMap_Vector_FindById)->Arg(1000);
BENCHMARK(ListVsMap_Map_FindById)   ->Arg(1000);
