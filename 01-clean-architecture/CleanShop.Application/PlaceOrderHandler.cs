using CleanShop.Domain;

namespace CleanShop.Application;

public class PlaceOrderHandler(IOrderRepository orders)
{
    public async Task<Guid> HandleAsync(string customerEmail, decimal total, CancellationToken ct)
    {
        var order = new Order(Guid.NewGuid(), customerEmail, total);

        await orders.AddAsync(order, ct);
        await orders.SaveChangesAsync(ct);
        return order.Id;
    }
}
