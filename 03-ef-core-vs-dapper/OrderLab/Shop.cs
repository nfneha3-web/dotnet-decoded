using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace OrderLab;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public string Status { get; set; } = "";
    public int TotalCents { get; set; }
}

public class OrderRow
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public int TotalCents { get; set; }
}

public class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Customer> Customers => Set<Customer>();

    public static DbContextOptions<ShopDb> Options(string connection, Action<string>? log = null)
    {
        var builder = new DbContextOptionsBuilder<ShopDb>().UseSqlite(connection);
        if (log is not null)
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        return builder.Options;
    }

    /// <summary>Creates a new database file with 100 customers and 10,000 orders.</summary>
    public static string Create(string file)
    {
        var connection = $"Data Source={file}";
        using var db = new ShopDb(Options(connection));
        SqliteConnection.ClearAllPools();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
        db.Customers.AddRange(Enumerable.Range(1, 100).Select(i => new Customer { Id = i, Name = $"Customer {i}" }));
        db.Orders.AddRange(Enumerable.Range(1, 10_000).Select(i => new Order
        {
            Id = i, CustomerId = (i - 1) % 100 + 1, Status = i % 3 == 0 ? "Shipped" : "Placed", TotalCents = 500 + i
        }));
        db.SaveChanges();
        return connection;
    }
}
