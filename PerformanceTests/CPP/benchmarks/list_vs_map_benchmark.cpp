#include <benchmark/benchmark.h>

#include <algorithm>
#include <numeric>
#include <unordered_map>
#include <vector>

/*
 * vector<int>  vs  unordered_map<int,int> 성능 비교
 *
 * C# 대응:
 *   std::vector<int>              ≈  List<int>
 *   std::unordered_map<int,int>   ≈  Dictionary<int,int>
 *
 * 비교 항목:
 *   1. Add/Insert  - 요소 추가
 *   2. Find/Lookup - 요소 탐색 (vector 는 O(n), unordered_map 은 O(1))
 *   3. Iterate     - 전체 순회
 */

// ─────────────────────────────────────────────────────────
// 1. Add / Insert
// ─────────────────────────────────────────────────────────

static void BM_Vector_PushBack(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    for (auto _ : state)
    {
        std::vector<int> vec;
        vec.reserve(N);
        for (int i = 0; i < N; ++i)
            vec.push_back(i);
        benchmark::DoNotOptimize(vec.data());
        benchmark::ClobberMemory();
    }
}
BENCHMARK(BM_Vector_PushBack)->Arg(100)->Arg(1'000)->Arg(10'000);

static void BM_UnorderedMap_Insert(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    for (auto _ : state)
    {
        std::unordered_map<int, int> map;
        map.reserve(N);
        for (int i = 0; i < N; ++i)
            map[i] = i;
        benchmark::DoNotOptimize(map);
        benchmark::ClobberMemory();
    }
}
BENCHMARK(BM_UnorderedMap_Insert)->Arg(100)->Arg(1'000)->Arg(10'000);

// ─────────────────────────────────────────────────────────
// 2. Find / Lookup
//    vector  : std::find  → O(n) 선형 탐색
//    unordered_map : find → O(1) 해시 조회
// ─────────────────────────────────────────────────────────

static void BM_Vector_LinearFind(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::vector<int> vec(N);
    std::iota(vec.begin(), vec.end(), 0);

    for (auto _ : state)
    {
        for (int i = 0; i < N; ++i)
        {
            auto it = std::find(vec.begin(), vec.end(), i);
            benchmark::DoNotOptimize(it);
        }
    }
    state.SetComplexityN(N);
}
BENCHMARK(BM_Vector_LinearFind)->Arg(100)->Arg(1'000)->Arg(10'000)->Complexity();

static void BM_UnorderedMap_Find(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::unordered_map<int, int> map;
    map.reserve(N);
    for (int i = 0; i < N; ++i)
        map[i] = i;

    for (auto _ : state)
    {
        for (int i = 0; i < N; ++i)
        {
            auto it = map.find(i);
            benchmark::DoNotOptimize(it);
        }
    }
    state.SetComplexityN(N);
}
BENCHMARK(BM_UnorderedMap_Find)->Arg(100)->Arg(1'000)->Arg(10'000)->Complexity();

// ─────────────────────────────────────────────────────────
// 3. Iterate
// ─────────────────────────────────────────────────────────

static void BM_Vector_Iterate(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::vector<int> vec(N);
    std::iota(vec.begin(), vec.end(), 0);

    for (auto _ : state)
    {
        int sum = 0;
        for (const auto& val : vec)
            sum += val;
        benchmark::DoNotOptimize(sum);
    }
}
BENCHMARK(BM_Vector_Iterate)->Arg(100)->Arg(1'000)->Arg(10'000);

static void BM_UnorderedMap_Iterate(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::unordered_map<int, int> map;
    map.reserve(N);
    for (int i = 0; i < N; ++i)
        map[i] = i;

    for (auto _ : state)
    {
        int sum = 0;
        for (const auto& [key, val] : map)
            sum += val;
        benchmark::DoNotOptimize(sum);
    }
}
BENCHMARK(BM_UnorderedMap_Iterate)->Arg(100)->Arg(1'000)->Arg(10'000);
