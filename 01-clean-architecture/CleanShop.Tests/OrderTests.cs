using CleanShop.Domain;

namespace CleanShop.Tests;

public class OrderTests
{
    private static Order NewOrder() => new(Guid.NewGuid(), "sam@example.com", 49.99m);

    [Fact]
    public void A_placed_order_can_be_cancelled()
    {
        var order = NewOrder();

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void A_shipped_order_cannot_be_cancelled()
    {
        var order = NewOrder();
        order.Ship();

        Assert.Throws<DomainException>(order.Cancel);
        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    [Fact]
    public void The_total_must_be_positive()
        => Assert.Throws<DomainException>(() => new Order(Guid.NewGuid(), "sam@example.com", 0));
}
