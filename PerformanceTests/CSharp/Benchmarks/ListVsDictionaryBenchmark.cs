using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

/// <summary>
/// List<T> vs Dictionary<TKey,TValue> 성능 비교
///
/// 비교 항목:
///   1. Add     - 요소 추가
///   2. Lookup  - 요소 탐색/조회
///   3. Iterate - 전체 순회
/// </summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
[GroupBenchmarksBy(BenchmarkDotNet.Configs.BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class ListVsDictionaryBenchmark
{
    [Params(100, 1_000, 10_000)]
    public int N;

    private List<int> _list = null!;
    private Dictionary<int, int> _dict = null!;

    [GlobalSetup]
    public void Setup()
    {
        _list = new List<int>(N);
        _dict = new Dictionary<int, int>(N);

        for (int i = 0; i < N; i++)
        {
            _list.Add(i);
            _dict[i] = i;
        }
    }

    // ─────────────────────────────────────────────
    // 1. Add
    // ─────────────────────────────────────────────

    [BenchmarkCategory("Add"), Benchmark(Baseline = true)]
    public List<int> List_Add()
    {
        var list = new List<int>(N);
        for (int i = 0; i < N; i++)
            list.Add(i);
        return list;
    }

    [BenchmarkCategory("Add"), Benchmark]
    public Dictionary<int, int> Dictionary_Add()
    {
        var dict = new Dictionary<int, int>(N);
        for (int i = 0; i < N; i++)
            dict[i] = i;
        return dict;
    }

    // ─────────────────────────────────────────────
    // 2. Lookup
    //    List.Contains 는 O(n) 선형 탐색
    //    Dictionary.TryGetValue 는 O(1) 해시 조회
    // ─────────────────────────────────────────────

    [BenchmarkCategory("Lookup"), Benchmark(Baseline = true)]
    public bool List_Contains()
    {
        bool found = false;
        for (int i = 0; i < N; i++)
            found = _list.Contains(i);
        return found;
    }

    [BenchmarkCategory("Lookup"), Benchmark]
    public bool Dictionary_TryGetValue()
    {
        bool found = false;
        for (int i = 0; i < N; i++)
            found = _dict.TryGetValue(i, out _);
        return found;
    }

    // ─────────────────────────────────────────────
    // 3. Iterate
    // ─────────────────────────────────────────────

    [BenchmarkCategory("Iterate"), Benchmark(Baseline = true)]
    public int List_Iterate()
    {
        int sum = 0;
        foreach (var item in _list)
            sum += item;
        return sum;
    }

    [BenchmarkCategory("Iterate"), Benchmark]
    public int Dictionary_Iterate()
    {
        int sum = 0;
        foreach (var kvp in _dict)
            sum += kvp.Value;
        return sum;
    }
}
