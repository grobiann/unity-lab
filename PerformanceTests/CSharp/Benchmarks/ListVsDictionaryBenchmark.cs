using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

/// <summary>
/// Entity[] / Dictionary<int,Entity> / BinarySearch - int Id 키 탐색 속도 비교
///
///   - Entity[]                : 전체를 순회하며 Id 비교               → O(n)
///   - Dictionary              : Id를 키로 해시 조회                   → O(1)
///   - SortedArray+BinarySearch: 정렬된 배열에 이진 탐색               → O(log n)
///
///   N: 함수 내 반복 횟수, Size: 데이터 구조 크기
/// </summary>
[BenchmarkSuite("FindById (int key)    : Array / Dictionary / BinarySearch 탐색 속도", order: 1)]
[Orderer(SummaryOrderPolicy.Declared)]
[MemoryDiagnoser]
public class ListVsDictionaryBenchmark
{
    public class Entity
    {
        public int Id    { get; init; }
        public int Value { get; init; }
    }

    private const int N = 1000;  // 함수 내 반복 횟수

    [Params(5,10,100,500)]
    public int Size;                  // 데이터 구조 크기 (탐색 대상 배열 길이)

    private Entity[] _entities       = null!;
    private Entity[] _sortedEntities = null!;
    private Dictionary<int, Entity> _dict = null!;
    private int[]    _searchKeys     = null!;   // 사전 생성된 탐색 키 (Random.Next를 핫패스 밖으로 추출)

    [GlobalSetup]
    public void Setup()
    {
        var rng = new Random();
        _entities = GetArray(Size, rng);

        _sortedEntities = (Entity[])_entities.Clone();
        Array.Sort(_sortedEntities, (a, b) => a.Id.CompareTo(b.Id));

        _dict = _entities.ToDictionary(e => e.Id);

        _searchKeys = new int[N];
        var srng = new Random();
        for (int i = 0; i < N; i++)
            _searchKeys[i] = _entities[srng.Next(Size)].Id;
    }

    private static Entity[] GetArray(int size, Random random)
    {
        var arr = new Entity[size];
        for (int i = 0; i < size; i++)
            arr[i] = new Entity { Id = random.Next(), Value = random.Next() };
        return arr;
    }

    [Benchmark(Baseline = true)]
    public Entity? Array_FindById()
    {
        Entity? result = null;
        for (int i = 0; i < N; i++)
        {
            int key = _searchKeys[i];
            for (int j = 0; j < _entities.Length; j++)
            {
                if (_entities[j].Id == key) { result = _entities[j]; break; }
            }
        }
        return result;
    }

    [Benchmark]
    public Entity? Dictionary_FindById()
    {
        Entity? result = null;
        for (int i = 0; i < N; i++)
            _dict.TryGetValue(_searchKeys[i], out result);
        return result;
    }

    [Benchmark]
    public Entity? SortedArray_BinarySearch_FindById()
    {
        Entity? result = null;
        for (int i = 0; i < N; i++)
        {
            int key = _searchKeys[i];
            int lo = 0, hi = Size - 1;
            while (lo <= hi)
            {
                int mid = lo + (hi - lo) / 2;
                int id  = _sortedEntities[mid].Id;
                if (id == key)        { result = _sortedEntities[mid]; break; }
                else if (id < key)      lo = mid + 1;
                else                    hi = mid - 1;
            }
        }
        return result;
    }
}
