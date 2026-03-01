using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Engines;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Order;

/// <summary>
/// List<T> vs Dictionary<TKey,TValue> 성능 비교
///
/// [FindById] N개의 Entity 컬렉션에서 Id로 특정 객체를 찾아 반환
///   - List       : 전체를 순회하며 Id 비교 → O(n)
///   - Dictionary : Id를 키로 해시 조회    → O(1)
///
/// [Memory] N개의 Entity를 담는 컨테이너 자체의 힙 할당량 측정
///   Entity 객체는 GlobalSetup 에서 미리 생성 → 컨테이너 내부 구조만 측정
///   baseline = Array (가장 단순한 구조, 순수 backing array 비용)
///   - Array      : header(24B) + N×8B                         → O(n)
///   - List       : Array + List 래퍼 객체(32B)                → O(n)
///   - HashSet    : 객체(64B) + Entry[](24+C×16B) + bucket[](24+C×4B)  C=소수
///   - Dictionary : 객체(80B) + Entry[](24+C×24B) + bucket[](24+C×4B)  C=소수
///   → Allocated 컬럼 확인
/// </summary>
[SimpleJob(RunStrategy.Throughput, warmupCount: 1, iterationCount: 3, invocationCount: 256)]
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.Declared)]
[RankColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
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
    private Entity[] _entities = null!;  // Memory 벤치마크용 사전 생성 Entity

    [GlobalSetup]
    public void Setup()
    {
        _entities = new Entity[N];
        _list = new List<Entity>(N);
        _dict = new Dictionary<int, Entity>(N);

        for (int i = 0; i < N; i++)
        {
            var entity = new Entity { Id = i, Value = i * 2 };
            _entities[i] = entity;
            _list.Add(entity);
            _dict[i] = entity;
        }
    }

    // ─────────────────────────────────────────────
    // FindById: 탐색 속도 비교
    //   0~N-1 전체 Id 순회하여 평균 탐색 비용 측정
    // ─────────────────────────────────────────────

    [BenchmarkCategory("FindById"), Benchmark(Baseline = true)]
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

    [BenchmarkCategory("FindById"), Benchmark]
    public Entity? Dictionary_FindById()
    {
        Entity? result = null;
        for (int i = 0; i < N; i++)
            _dict.TryGetValue(i, out result);
        return result;
    }

    // ─────────────────────────────────────────────
    // Memory: 컨테이너 자체의 힙 할당량
    //   _entities 는 GlobalSetup 에서 미리 생성 → 측정 대상 제외
    //   컨테이너만 새로 생성하여 참조만 추가
    //   → Allocated = backing array / buckets 등 내부 구조만 반영
    // ─────────────────────────────────────────────

    [BenchmarkCategory("Memory"), Benchmark(Baseline = true)]
    public Entity[] Array_Memory()
    {
        var arr = new Entity[N];
        for (int i = 0; i < N; i++)
            arr[i] = _entities[i];
        return arr;
    }

    [BenchmarkCategory("Memory"), Benchmark]
    public List<Entity> List_Memory()
    {
        var list = new List<Entity>(N);
        for (int i = 0; i < N; i++)
            list.Add(_entities[i]);
        return list;
    }

    [BenchmarkCategory("Memory"), Benchmark]
    public HashSet<Entity> HashSet_Memory()
    {
        var set = new HashSet<Entity>(N);
        for (int i = 0; i < N; i++)
            set.Add(_entities[i]);
        return set;
    }

    [BenchmarkCategory("Memory"), Benchmark]
    public Dictionary<int, Entity> Dictionary_Memory()
    {
        var dict = new Dictionary<int, Entity>(N);
        for (int i = 0; i < N; i++)
            dict[i] = _entities[i];
        return dict;
    }
}
