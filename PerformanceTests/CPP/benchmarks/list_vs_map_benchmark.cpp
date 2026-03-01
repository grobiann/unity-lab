#include <benchmark/benchmark.h>

#include <algorithm>
#include <cstdio>
#include <random>
#include <string>
#include <unordered_map>
#include <vector>

/*
 * std::vector vs std::unordered_map vs BinarySearch 성능 비교
 *
 * C# 대응:
 *   std::vector (linear search)      ≈  List<Entity>               O(n)
 *   std::unordered_map               ≈  Dictionary<int,Entity>     O(1)
 *   sorted vector + std::lower_bound ≈  SortedArray+BinarySearch   O(log n)
 *
 * [FindById] int 키 탐색
 * [FindById_String] string 키 탐색 (5자리 제로패딩, ex: "00010")
 *   → int 키 vs string 키의 해시/비교 비용 차이를 동일 조건에서 측정
 *   EntityStr 을 별도 사용: Entity(int) 에 string 필드 추가 시
 *   struct 크기가 커져 기존 FindById 캐시 특성이 변질되기 때문
 *
 * ※ C++ 전용 제외 항목 (C#에는 존재):
 *   - std::map (SortedList 대응) — 레드-블랙 트리 오버헤드로 실용성 낮아 제외
 *   - Memory 카테고리 — C++은 힙 할당량 자동 측정이 불가능해 제외
 */

struct Entity
{
    int id;
    int value;
};

struct EntityStr
{
    std::string sid;  // 5자리 제로패딩 문자열 ID (ex: "00010")
    int value;
};

// 탐색 키를 Fisher-Yates 셔플 (seed 42 고정 → 재현성 유지)
// 순차 접근 시 발생하는 Branch Prediction / 캐시 편향 / DCE 위험 제거
static std::vector<int> make_shuffled_keys(int N)
{
    std::vector<int> keys(N);
    for (int i = 0; i < N; ++i) keys[i] = i * 10;
    std::mt19937 rng(42);
    std::shuffle(keys.begin(), keys.end(), rng);
    return keys;
}

// string 탐색 키 셔플 (동일 seed 42 → int 키와 접근 패턴 동일, 공정 비교)
static std::vector<std::string> make_shuffled_string_keys(int N)
{
    std::vector<std::string> keys(N);
    char buf[16];
    for (int i = 0; i < N; ++i)
    {
        std::snprintf(buf, sizeof(buf), "%05d", i * 10);
        keys[i] = buf;
    }
    std::mt19937 rng(42);
    std::shuffle(keys.begin(), keys.end(), rng);
    return keys;
}

// ─────────────────────────────────────────────────────────
// FindById: int 키 탐색 속도 비교
//   셔플된 키 순서로 N회 탐색 → 평균 탐색 비용 측정
// ─────────────────────────────────────────────────────────

// C# List_FindById  →  O(n) 선형 탐색
static void FindById_Vector_Linear(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::vector<Entity> vec;
    vec.reserve(N);
    for (int i = 0; i < N; ++i)
        vec.push_back({i * 10, i * 2});

    const auto keys = make_shuffled_keys(N);

    for (auto _ : state)
        for (int i = 0; i < N; ++i)
        {
            const int key = keys[i];
            auto it = std::find_if(vec.begin(), vec.end(),
                                   [key](const Entity& e) { return e.id == key; });
            benchmark::DoNotOptimize(it);
        }
}

// C# Dictionary_FindById  →  O(1) 해시 조회
static void FindById_UnorderedMap(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::unordered_map<int, Entity> map;
    map.reserve(N);
    for (int i = 0; i < N; ++i)
        map[i * 10] = {i * 10, i * 2};

    const auto keys = make_shuffled_keys(N);

    for (auto _ : state)
        for (int i = 0; i < N; ++i)
        {
            auto it = map.find(keys[i]);
            benchmark::DoNotOptimize(it);
        }
}

// C# SortedArray_BinarySearch_FindById  →  O(log n) 이진 탐색
static void FindById_SortedVector_BinarySearch(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::vector<Entity> vec;
    vec.reserve(N);
    for (int i = 0; i < N; ++i)
        vec.push_back({i * 10, i * 2});  // id 순서대로 삽입 → 이미 정렬된 상태

    const auto keys = make_shuffled_keys(N);

    for (auto _ : state)
        for (int i = 0; i < N; ++i)
        {
            const int key = keys[i];
            auto it = std::lower_bound(vec.begin(), vec.end(), key,
                                       [](const Entity& e, int val) { return e.id < val; });
            benchmark::DoNotOptimize(it);
        }
}

// ─────────────────────────────────────────────────────────
// FindById_String: string 키 탐색 속도 비교
//   키 타입만 string으로 변경, 나머지 조건 동일
//   동일 seed(42) 셔플 → int 키 결과와 직접 비교 가능
//   EntityStr 별도 사용 (Entity struct 크기 오염 방지)
// ─────────────────────────────────────────────────────────

// C# List_FindByStringId  →  O(n) 선형 탐색 (string 비교)
static void FindById_Vector_Linear_String(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::vector<EntityStr> vec;
    vec.reserve(N);
    char buf[16];
    for (int i = 0; i < N; ++i)
    {
        std::snprintf(buf, sizeof(buf), "%05d", i * 10);
        vec.push_back({buf, i * 2});
    }

    const auto keys = make_shuffled_string_keys(N);

    for (auto _ : state)
        for (int i = 0; i < N; ++i)
        {
            const auto& key = keys[i];
            auto it = std::find_if(vec.begin(), vec.end(),
                                   [&key](const EntityStr& e) { return e.sid == key; });
            benchmark::DoNotOptimize(it);
        }
}

// C# Dictionary_FindByStringId  →  O(1) 해시 조회 (string 해시)
static void FindById_UnorderedMap_String(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::unordered_map<std::string, EntityStr> map;
    map.reserve(N);
    char buf[16];
    for (int i = 0; i < N; ++i)
    {
        std::snprintf(buf, sizeof(buf), "%05d", i * 10);
        map[buf] = {buf, i * 2};
    }

    const auto keys = make_shuffled_string_keys(N);

    for (auto _ : state)
        for (int i = 0; i < N; ++i)
        {
            auto it = map.find(keys[i]);
            benchmark::DoNotOptimize(it);
        }
}

// C# SortedArray_BinarySearch_FindByStringId  →  O(log n) 이진 탐색 (string 비교)
static void FindById_SortedVector_BinarySearch_String(benchmark::State& state)
{
    const int N = static_cast<int>(state.range(0));
    std::vector<EntityStr> vec;
    vec.reserve(N);
    char buf[16];
    for (int i = 0; i < N; ++i)
    {
        std::snprintf(buf, sizeof(buf), "%05d", i * 10);
        vec.push_back({buf, i * 2});  // sid 제로패딩 → 삽입 순서 = 사전 순서
    }

    const auto keys = make_shuffled_string_keys(N);

    for (auto _ : state)
        for (int i = 0; i < N; ++i)
        {
            const auto& key = keys[i];
            auto it = std::lower_bound(vec.begin(), vec.end(), key,
                                       [](const EntityStr& e, const std::string& val) { return e.sid < val; });
            benchmark::DoNotOptimize(it);
        }
}

// N값별로 같은 N의 모든 자료구조를 번갈아 등록 → 출력 시 같은 N끼리 나란히 표시
#define REGISTER_N(N)                                                        \
    BENCHMARK(FindById_Vector_Linear)                  ->Arg(N);            \
    BENCHMARK(FindById_UnorderedMap)                   ->Arg(N);            \
    BENCHMARK(FindById_SortedVector_BinarySearch)      ->Arg(N);            \
    BENCHMARK(FindById_Vector_Linear_String)           ->Arg(N);            \
    BENCHMARK(FindById_UnorderedMap_String)            ->Arg(N);            \
    BENCHMARK(FindById_SortedVector_BinarySearch_String)->Arg(N);

REGISTER_N(5)
REGISTER_N(10)
REGISTER_N(100)
REGISTER_N(1000)
