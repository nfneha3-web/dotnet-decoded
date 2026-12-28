using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace OrderLab;

/// <summary>The same reads, written with EF Core and with Dapper. Each call works like one web request.</summary>
public class OrderQueries(string connection, DbContextOptions<ShopDb> options)
{
    // ---- one order
    public Order? OneWithEf(int id)
    {
        using var db = new ShopDb(options);
        return db.Orders.FirstOrDefault(o => o.Id == id);
    }

    public Order? OneWithDapper(int id)
    {
        using var db = new SqliteConnection(connection);
        return db.QueryFirstOrDefault<Order>(
            """
            SELECT Id, CustomerId, Status, TotalCents
            FROM Orders WHERE Id = @id
            """, new { id });
    }

    // ---- 1,000 orders
    public List<Order> ManyWithEf()
    {
        using var db = new ShopDb(options);
        return db.Orders
            .OrderBy(o => o.Id).Take(1000).ToList();
    }

    public List<Order> ManyWithEfNoTracking()
    {
        using var db = new ShopDb(options);
        return db.Orders.AsNoTracking()
            .OrderBy(o => o.Id).Take(1000).ToList();
    }

    public List<Order> ManyWithDapper()
    {
        using var db = new SqliteConnection(connection);
        return db.Query<Order>(
            "SELECT Id, CustomerId, Status, TotalCents FROM Orders ORDER BY Id LIMIT 1000").AsList();
    }

    // ---- 100 orders with the customer name
    public List<OrderRow> NamesOneByOne()
    {
        using var db = new ShopDb(options);
        var rows = new List<OrderRow>();
        var orders = db.Orders.AsNoTracking()
            .OrderBy(o => o.Id).Take(100).ToList();
        foreach (var order in orders)
        {
            var customer = db.Customers.AsNoTracking()
                .First(c => c.Id == order.CustomerId);
            rows.Add(new OrderRow
            {
                Id = order.Id, TotalCents = order.TotalCents,
                CustomerName = customer.Name
            });
        }
        return rows;
    }

    public List<OrderRow> NamesInOneQuery()
    {
        using var db = new ShopDb(options);
        return db.Orders
            .OrderBy(o => o.Id).Take(100)
            .Select(o => new OrderRow
            {
                Id = o.Id, TotalCents = o.TotalCents,
                CustomerName = o.Customer!.Name
            })
            .ToList();
    }

    public List<OrderRow> NamesWithDapper()
    {
        using var db = new SqliteConnection(connection);
        return db.Query<OrderRow>("""
            SELECT o.Id, c.Name AS CustomerName, o.TotalCents
            FROM Orders o JOIN Customers c ON c.Id = o.CustomerId
            ORDER BY o.Id LIMIT 100
            """).AsList();
    }
}
