using CleanShop.Domain;

namespace CleanShop.Application;

// The Application layer says WHAT it needs. Infrastructure decides HOW.
public interface IOrderRepository
{
    Task<Order?> FindAsync(Guid id, CancellationToken ct);
    Task AddAsync(Order order, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
