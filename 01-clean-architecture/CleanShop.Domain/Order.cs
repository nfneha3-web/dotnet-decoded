namespace CleanShop.Domain;

public enum OrderStatus { Placed, Shipped, Cancelled }

public class Order
{
    public Guid Id { get; private set; }
    public string CustomerEmail { get; private set; }
    public decimal Total { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Placed;

    public Order(Guid id, string customerEmail, decimal total)
    {
        if (string.IsNullOrWhiteSpace(customerEmail))
            throw new DomainException("A customer email is required.");
        if (total <= 0)
            throw new DomainException("The total must be greater than zero.");

        Id = id;
        CustomerEmail = customerEmail;
        Total = total;
    }

    public void Ship()
    {
        if (Status != OrderStatus.Placed)
            throw new DomainException($"A {Status} order cannot be shipped.");

        Status = OrderStatus.Shipped;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Shipped)
            throw new DomainException("A shipped order cannot be cancelled.");

        Status = OrderStatus.Cancelled;
    }
}
