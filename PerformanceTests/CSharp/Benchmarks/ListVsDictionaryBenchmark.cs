using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Engines;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;

/// <summary>
/// List<T> vs Dictionary<TKey,TValue> 성능 비교
///
/// 시나리오: N개의 Entity 컬렉션에서 Id로 특정 객체를 찾아 반환
///   - List       : 전체를 순회하며 Id 비교 → O(n)
///   - Dictionary : Id를 키로 해시 조회    → O(1)
/// </summary>
[SimpleJob(RunStrategy.ColdStart, warmupCount: 1, iterationCount: 3)]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class ListVsDictionaryBenchmark
{
    public class Entity
    {
        public int Id { get; init; }
        public int Value { get; init; }
    }

    [Params(1, 5, 10, 100, 1_000)]
    public int N;

    private List<Entity> _list = null!;
    private Dictionary<int, Entity> _dict = null!;

    [GlobalSetup]
    public void Setup()
    {
        _list = new List<Entity>(N);
        _dict = new Dictionary<int, Entity>(N);

        for (int i = 0; i < N; i++)
        {
            var entity = new Entity { Id = i, Value = i * 2 };
            _list.Add(entity);
            _dict[i] = entity;
        }
    }

    // Id로 Entity를 찾아 반환 - 0~N-1 전체 Id 순회하여 평균 탐색 비용 측정
    [Benchmark(Baseline = true)]
    public Entity? List_FindById()
    {
        Entity? result = null;
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < _list.Count; j++)
            {
                if (_list[j].Id == i)
                {
                    result = _list[j];
                    break;
                }
            }
        }
        return result;
    }

    [Benchmark]
    public Entity? Dictionary_FindById()
    {
        Entity? result = null;
        for (int i = 0; i < N; i++)
            _dict.TryGetValue(i, out result);
        return result;
    }
}
