using BenchmarkDotNet.Attributes;

/// <summary>
/// N개의 Entity를 담는 컨테이너 자체의 힙 할당량 측정
///   Entity 객체는 생성하지 않고 컨테이너 내부 구조(backing array 등)만 측정
///   baseline = Array (가장 단순한 구조, 순수 backing array 비용)
///   - Array      : header(24B) + N×8B                         → O(n)
///   - List       : Array + List 래퍼 객체(32B)                → O(n)
///   - HashSet    : 객체(64B) + Entry[](24+C×16B) + bucket[](24+C×4B)  C=소수
///   - Dictionary : 객체(80B) + Entry[](24+C×24B) + bucket[](24+C×4B)  C=소수
///   → Allocated 컬럼 확인
/// </summary>
[BenchmarkSuite("Container Memory      : 컨테이너 힙 할당량 측정", order: 2)]
[MemoryDiagnoser]
public class ContainerMemoryBenchmark
{
    public class Entity
    {
        public int Id { get; init; }
        public int Value { get; init; }
    }

    [Params(5, 10, 100, 500)]
    public int N;

    [Benchmark(Baseline = true)]
    public Entity[] Array_Memory()
    {
        var arr = new Entity[N];
        return arr;
    }

    [Benchmark]
    public List<Entity> List_Memory()
    {
        var list = new List<Entity>(N);
        return list;
    }

    [Benchmark]
    public HashSet<Entity> HashSet_Memory()
    {
        var set = new HashSet<Entity>(N);
        return set;
    }

    [Benchmark]
    public Dictionary<int, Entity> Dictionary_Memory()
    {
        var dict = new Dictionary<int, Entity>(N);
        return dict;
    }
}
