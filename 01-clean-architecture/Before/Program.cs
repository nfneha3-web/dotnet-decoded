using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ShopDb>(o => o.UseSqlite("Data Source=before.db"));
var app = builder.Build();

// The "before" version: HTTP, business rule and database in one place.
app.MapPost("/orders/{id:guid}/cancel", async (Guid id, ShopDb db) =>
{
    var order = await db.Orders.FindAsync(id);      // database
    if (order is null) return Results.NotFound();   // HTTP

    if (order.Status == "Shipped")                  // business rule
        return Results.Conflict("Too late!");       // HTTP

    order.Status = "Cancelled";                     // business rule
    await db.SaveChangesAsync();                    // database
    return Results.NoContent();                     // HTTP
});

app.Run();

class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<OrderRow> Orders => Set<OrderRow>();
}

class OrderRow
{
    public Guid Id { get; set; }
    public string Status { get; set; } = "Placed";
}
