namespace CleanShop.Application;

public class CancelOrderHandler(IOrderRepository orders)
{
    // Returns false when the order does not exist.
    public async Task<bool> HandleAsync(Guid id, CancellationToken ct)
    {
        var order = await orders.FindAsync(id, ct);
        if (order is null) return false;

        order.Cancel();

        await orders.SaveChangesAsync(ct);
        return true;
    }
}
