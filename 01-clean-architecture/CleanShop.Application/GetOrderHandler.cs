namespace CleanShop.Application;

public record OrderDto(Guid Id, string CustomerEmail, decimal Total, string Status);

public class GetOrderHandler(IOrderRepository orders)
{
    public async Task<OrderDto?> HandleAsync(Guid id, CancellationToken ct)
    {
        var order = await orders.FindAsync(id, ct);
        return order is null
            ? null
            : new OrderDto(order.Id, order.CustomerEmail, order.Total, order.Status.ToString());
    }
}
