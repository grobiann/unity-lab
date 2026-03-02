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
 *   K              : iteration count inside function (C# const int N = 1000)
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

static constexpr int K = 10000;  // Iteration count inside function (C# const int N = 1000)

struct Entity
{
    int id;
    int value;
};

// -----------------------------------------------------------
// FindById: int key lookup speed comparison
//   Generate random data, then K searches with pre-cached keys
//   Pointer-based access eliminates array index calculation overhead
// -----------------------------------------------------------

// C# Array_FindById  →  O(n) linear search
static void FindById_Vector_Linear(benchmark::State& state)
{
    // Pause timing during setup
    state.PauseTiming();

    const int N = static_cast<int>(state.range(0));

    std::mt19937 rng(std::random_device{}());
    std::uniform_int_distribution<int> dist(0, INT_MAX);

    std::vector<Entity> vec;
    vec.reserve(N);
    for (int i = 0; i < N; ++i)
        vec.push_back({dist(rng), dist(rng)});

    // Pre-cache search keys: extract ids from random indices in vec (C# _searchKeys equivalent)
    std::mt19937 srng(std::random_device{}());
    std::uniform_int_distribution<int> idx(0, N - 1);
    std::vector<int> searchKeys(K);
    for (int i = 0; i < K; ++i)
        searchKeys[i] = vec[idx(srng)].id;

    // Pointer cache: pre-calculated before benchmark loop
    const int* search_keys_ptr = searchKeys.data();
    const int* search_keys_end = search_keys_ptr + K;
    const Entity* vec_ptr = vec.data();
    const Entity* vec_end = vec_ptr + vec.size();

    // Resume timing for actual benchmark
    state.ResumeTiming();

    for (auto _ : state)
    {
        // Iterate search keys with pointer
        for (const int* key_ptr = search_keys_ptr; key_ptr != search_keys_end; ++key_ptr)
        {
            const int key = *key_ptr;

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
    // Pause timing during setup
    state.PauseTiming();

    const int N = static_cast<int>(state.range(0));

    std::mt19937 rng(std::random_device{}());
    std::uniform_int_distribution<int> dist(0, INT_MAX);

    std::vector<Entity> vec;
    vec.reserve(N);
    for (int i = 0; i < N; ++i)
        vec.push_back({dist(rng), dist(rng)});

    std::unordered_map<int, Entity> map;
    map.reserve(N);
    for (const auto& e : vec)
        map[e.id] = e;

    std::mt19937 srng(std::random_device{}());
    std::uniform_int_distribution<int> idx(0, N - 1);
    std::vector<int> searchKeys(K);
    for (int i = 0; i < K; ++i)
        searchKeys[i] = vec[idx(srng)].id;

    // Pointer cache
    const int* search_keys_ptr = searchKeys.data();
    const int* search_keys_end = search_keys_ptr + K;

    // Resume timing for actual benchmark
    state.ResumeTiming();

    for (auto _ : state)
    {
        // Iterate search keys with pointer
        for (const int* key_ptr = search_keys_ptr; key_ptr != search_keys_end; ++key_ptr)
        {
            auto it = map.find(*key_ptr);
            benchmark::DoNotOptimize(it);
        }
    }
}

// C# SortedArray_BinarySearch_FindById  →  O(log n) binary search
static void FindById_SortedVector_BinarySearch(benchmark::State& state)
{
    // Pause timing during setup
    state.PauseTiming();

    const int N = static_cast<int>(state.range(0));

    std::mt19937 rng(std::random_device{}());
    std::uniform_int_distribution<int> dist(0, INT_MAX);

    std::vector<Entity> vec;
    vec.reserve(N);
    for (int i = 0; i < N; ++i)
        vec.push_back({dist(rng), dist(rng)});

    std::vector<Entity> sorted_vec = vec;
    std::sort(sorted_vec.begin(), sorted_vec.end(),
              [](const Entity& a, const Entity& b) { return a.id < b.id; });

    std::mt19937 srng(std::random_device{}());
    std::uniform_int_distribution<int> idx(0, N - 1);
    std::vector<int> searchKeys(K);
    for (int i = 0; i < K; ++i)
        searchKeys[i] = vec[idx(srng)].id;

    // Pointer cache
    const int* search_keys_ptr = searchKeys.data();
    const int* search_keys_end = search_keys_ptr + K;
    const Entity* sorted_vec_ptr = sorted_vec.data();
    const Entity* sorted_vec_end = sorted_vec_ptr + sorted_vec.size();

    // Resume timing for actual benchmark
    state.ResumeTiming();

    for (auto _ : state)
    {
        // Iterate search keys with pointer
        for (const int* key_ptr = search_keys_ptr; key_ptr != search_keys_end; ++key_ptr)
        {
            const int key = *key_ptr;

            // Pointer-based binary search
            const Entity* lo = sorted_vec_ptr;
            const Entity* hi = sorted_vec_end - 1;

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

// Register all data structures for each N value alternately -> same N values appear side-by-side in output
BENCHMARK(FindById_Vector_Linear)->Arg(1);
BENCHMARK(FindById_UnorderedMap)->Arg(1);
BENCHMARK(FindById_SortedVector_BinarySearch)->Arg(1);

BENCHMARK(FindById_Vector_Linear)->Arg(3);
BENCHMARK(FindById_UnorderedMap)->Arg(3);
BENCHMARK(FindById_SortedVector_BinarySearch)->Arg(3);

BENCHMARK(FindById_Vector_Linear)->Arg(5);
BENCHMARK(FindById_UnorderedMap)->Arg(5);
BENCHMARK(FindById_SortedVector_BinarySearch)->Arg(5);

BENCHMARK(FindById_Vector_Linear)->Arg(10);
BENCHMARK(FindById_UnorderedMap)->Arg(10);
BENCHMARK(FindById_SortedVector_BinarySearch)->Arg(10);

BENCHMARK(FindById_Vector_Linear)->Arg(100);
BENCHMARK(FindById_UnorderedMap)->Arg(100);
BENCHMARK(FindById_SortedVector_BinarySearch)->Arg(100);

BENCHMARK(FindById_Vector_Linear)->Arg(500);
BENCHMARK(FindById_UnorderedMap)->Arg(500);
BENCHMARK(FindById_SortedVector_BinarySearch)->Arg(500);
