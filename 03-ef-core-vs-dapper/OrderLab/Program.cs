using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using BenchmarkDotNet.Toolchains.InProcess.Emit;
using OrderLab;

if (args.Contains("bench"))
{
    var job = Job.Default.WithToolchain(InProcessEmitToolchain.Instance).WithWarmupCount(6).WithIterationCount(12);
    BenchmarkRunner.Run<Benchmarks>(DefaultConfig.Instance.AddJob(job).HideColumns(Column.Job, Column.Toolchain, Column.IterationCount, Column.WarmupCount));
    return;
}

// Count the SQL commands that EF Core sends for the same list of 100 orders.
var connection = ShopDb.Create("demo.db");
var sent = 0;
var queries = new OrderQueries(connection, ShopDb.Options(connection, _ => sent++));

Console.WriteLine("1. Load each customer inside the loop");
Console.WriteLine($"{queries.NamesOneByOne().Count} orders, {sent} SQL queries");

sent = 0;
Console.WriteLine();
Console.WriteLine("2. Ask for everything at once");
Console.WriteLine($"{queries.NamesInOneQuery().Count} orders, {sent} SQL query");
