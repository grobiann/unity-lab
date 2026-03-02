#include <benchmark/benchmark.h>

#include <algorithm>
#include <climits>
#include <random>
#include <unordered_map>
#include <vector>

/*
 * std::vector vs std::unordered_map vs BinarySearch performance comparison
 *
 * C# equivalent:
 *   std::vector (linear search)      ≈  Entity[]               Array_FindById             O(n)
 *   std::unordered_map               ≈  Dictionary<int,Entity>  Dictionary_FindById        O(1)
 *   sorted vector + std::lower_bound ≈  SortedArray             BinarySearch_FindById      O(log n)
 *
 * [FindById] int key search
 *   state.range(0) : data structure size (C# [Params(5,10,100,500)])
 *   N              : iteration count inside function (C# const int N = 1000)
 *
 * Data generation: std::mt19937 + std::random_device  (C# new Random() equivalent)
 * Search keys    : pre-cached during setup           (C# _searchKeys[] equivalent)
 *
 * Optimization: pointer-based access (eliminates index calculation)
 *   - searchKeys[i] → pointer increment (++ptr)
 *   - vec[i] → pointer dereference (*ptr)
 *   Result: array index calculation overhead eliminated
 *
 * NOTE: C++-only exclusions (not in C#):
 *   - Memory category — excluded as C++ cannot auto-measure heap allocations
 */

static constexpr int N = 1000;  // Iteration count inside function (C# const int N = 1000)

struct Entity
{
    int id;
    int value;
};

// -----------------------------------------------------------
// FindById: int key lookup speed comparison
//   Generate random data, then N searches with pre-cached keys
//   Pointer-based access eliminates array index calculation overhead
// -----------------------------------------------------------

// Unified setup: initializes all data structures for all benchmarks
struct BenchmarkData {
    std::vector<Entity> vec;
    std::unordered_map<int, Entity> map;
    std::vector<Entity> sortedVec;
    std::vector<int> searchKeys;
};

static BenchmarkData Setup(int Size)
{
    // Generate base vector with random entities
    std::mt19937 rng(std::random_device{}());
    std::uniform_int_distribution<int> dist(0, INT_MAX);

    std::vector<Entity> vec;
    vec.reserve(Size);
    for (int i = 0; i < Size; ++i)
        vec.push_back({dist(rng), dist(rng)});

    // Create hash map from vector
    std::unordered_map<int, Entity> map;
    map.reserve(Size);
    for (const auto& e : vec)
        map[e.id] = e;

    // Create sorted vector from base vector
    std::vector<Entity> sortedVec = vec;
    std::sort(sortedVec.begin(), sortedVec.end(),
              [](const Entity& a, const Entity& b) { return a.id < b.id; });

    // Generate pre-cached search keys from random entity IDs
    std::mt19937 srng(std::random_device{}());
    std::uniform_int_distribution<int> idx(0, Size - 1);
    std::vector<int> searchKeys(N);
    for (int i = 0; i < N; ++i)
        searchKeys[i] = vec[idx(srng)].id;

    return {std::move(vec), std::move(map), std::move(sortedVec), std::move(searchKeys)};
}

// C# Array_FindById  →  O(n) linear search
static void FindById_Vector_Linear(benchmark::State& state)
{
    const int Size = static_cast<int>(state.range(0));
    auto data = Setup(Size);

    const Entity* vec_ptr = data.vec.data();
    const Entity* vec_end = vec_ptr + data.vec.size();
    const int* search_keys_ptr = data.searchKeys.data();

    for (auto _ : state)
    {
        // Iterate search keys with explicit loop using N
        for (int i = 0; i < N; ++i)
        {
            const int key = search_keys_ptr[i];

            // Iterate vector with pointer (no index calculation)
            for (const Entity* elem_ptr = vec_ptr; elem_ptr != vec_end; ++elem_ptr)
            {
                if (elem_ptr->id == key)
                {
                    benchmark::DoNotOptimize(elem_ptr);
                    break;
                }
            }
        }
    }
}

// C# Dictionary_FindById  →  O(1) hash lookup
static void FindById_UnorderedMap(benchmark::State& state)
{
    const int Size = static_cast<int>(state.range(0));
    auto data = Setup(Size);

    for (auto _ : state)
    {
        // Iterate search keys with explicit loop using N
        for (int i = 0; i < N; ++i)
        {
            auto it = data.map.find(data.searchKeys[i]);
            benchmark::DoNotOptimize(it);
        }
    }
}

// C# SortedArray_BinarySearch_FindById  →  O(log n) binary search
static void FindById_SortedVector_BinarySearch(benchmark::State& state)
{
    const int Size = static_cast<int>(state.range(0));
    auto data = Setup(Size);

    for (auto _ : state)
    {
        // Iterate search keys with explicit loop using N
        for (int i = 0; i < N; ++i)
        {
            const int key = data.searchKeys[i];

            // Pointer-based binary search
            const Entity* lo = data.sortedVec.data();
            const Entity* hi = data.sortedVec.data() + data.sortedVec.size() - 1;

            while (lo <= hi)
            {
                const Entity* mid = lo + (hi - lo) / 2;
                if (mid->id == key)
                {
                    benchmark::DoNotOptimize(mid);
                    break;
                }
                else if (mid->id < key)
                {
                    lo = mid + 1;
                }
                else
                {
                    hi = mid - 1;
                }
            }
        }
    }
}

// Register all data structures for each Size value alternately -> same Size values appear side-by-side in output
#define REGISTER_SIZE(Size)                                                              \
    BENCHMARK(FindById_Vector_Linear)->Arg(Size);                     \
    BENCHMARK(FindById_UnorderedMap)->Arg(Size);                      \
    BENCHMARK(FindById_SortedVector_BinarySearch)->Arg(Size);

REGISTER_SIZE(1)
REGISTER_SIZE(5)
REGISTER_SIZE(10)
REGISTER_SIZE(50)
REGISTER_SIZE(100)
