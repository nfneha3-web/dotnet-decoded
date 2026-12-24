using CleanShop.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace CleanShop.Infrastructure;

public static class StorageExtensions
{
    public static IServiceCollection AddInMemoryStorage(this IServiceCollection services)
        => services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

    public static IServiceCollection AddSqliteStorage(this IServiceCollection services, string connectionString)
        => services
            .AddDbContext<ShopDbContext>(o => o.UseSqlite(connectionString))
            .AddScoped<IOrderRepository, SqliteOrderRepository>()
            .AddHostedService<DatabaseCreator>();

    // Good enough for a demo. Use EF Core migrations in a real app.
    private class DatabaseCreator(IServiceScopeFactory scopes) : IHostedService
    {
        public async Task StartAsync(CancellationToken ct)
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();
            await db.Database.EnsureCreatedAsync(ct);
        }

        public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
