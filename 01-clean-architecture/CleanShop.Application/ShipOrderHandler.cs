namespace CleanShop.Application;

public class ShipOrderHandler(IOrderRepository orders)
{
    // Returns false when the order does not exist.
    public async Task<bool> HandleAsync(Guid id, CancellationToken ct)
    {
        var order = await orders.FindAsync(id, ct);
        if (order is null) return false;

        order.Ship();

        await orders.SaveChangesAsync(ct);
        return true;
    }
}
