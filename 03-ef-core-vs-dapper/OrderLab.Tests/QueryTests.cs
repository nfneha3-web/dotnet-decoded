using OrderLab;

namespace OrderLab.Tests;

public class QueryTests
{
    private static OrderQueries Create(string name, Action<string>? log = null)
    {
        var connection = ShopDb.Create($"{name}.db");
        return new OrderQueries(connection, ShopDb.Options(connection, log));
    }

    private static object Key(Order o) => (o.Id, o.CustomerId, o.Status, o.TotalCents);
    private static object Key(OrderRow o) => (o.Id, o.CustomerName, o.TotalCents);

    [Fact]
    public void One_order_is_the_same_in_both()
    {
        var q = Create("one");
        Assert.Equal(Key(q.OneWithEf(5000)!), Key(q.OneWithDapper(5000)!));
        Assert.Null(q.OneWithEf(-1));
        Assert.Null(q.OneWithDapper(-1));
    }

    [Fact]
    public void A_thousand_orders_are_the_same_in_all_three()
    {
        var q = Create("many");
        var ef = q.ManyWithEf().Select(Key).ToList();
        Assert.Equal(1000, ef.Count);
        Assert.Equal(ef, q.ManyWithEfNoTracking().Select(Key));
        Assert.Equal(ef, q.ManyWithDapper().Select(Key));
    }

    [Fact]
    public void Names_are_the_same_in_all_three()
    {
        var q = Create("names");
        var slow = q.NamesOneByOne().Select(Key).ToList();
        Assert.Equal(100, slow.Count);
        Assert.Equal(slow, q.NamesInOneQuery().Select(Key));
        Assert.Equal(slow, q.NamesWithDapper().Select(Key));
    }

    [Fact]
    public void Loading_inside_the_loop_sends_101_queries()
    {
        var sent = 0;
        var q = Create("count", _ => sent++);
        q.NamesOneByOne();
        Assert.Equal(101, sent);
        sent = 0;
        q.NamesInOneQuery();
        Assert.Equal(1, sent);
    }
}
