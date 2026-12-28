using BenchmarkDotNet.Attributes;

namespace OrderLab;

[MemoryDiagnoser]
public class Benchmarks
{
    private OrderQueries _queries = null!;

    [GlobalSetup]
    public void Setup()
    {
        var connection = ShopDb.Create("bench.db");
        _queries = new OrderQueries(connection, ShopDb.Options(connection));
    }

    [Benchmark] public object? One_EfCore() => _queries.OneWithEf(5000);
    [Benchmark] public object? One_Dapper() => _queries.OneWithDapper(5000);

    [Benchmark] public object Many_EfCore() => _queries.ManyWithEf();
    [Benchmark] public object Many_EfCore_NoTracking() => _queries.ManyWithEfNoTracking();
    [Benchmark] public object Many_Dapper() => _queries.ManyWithDapper();

    [Benchmark] public object Names_EfCore_OneByOne() => _queries.NamesOneByOne();
    [Benchmark] public object Names_EfCore_OneQuery() => _queries.NamesInOneQuery();
    [Benchmark] public object Names_Dapper() => _queries.NamesWithDapper();
}
