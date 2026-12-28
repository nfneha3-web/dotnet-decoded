namespace AsyncLab;

// Each call takes one second, like a slow web service.
public class Dashboard
{
    public async Task<string> GetOrders()   { await Task.Delay(1000); return "orders"; }
    public async Task<string> GetInvoices() { await Task.Delay(1000); return "invoices"; }
    public async Task<string> GetReviews()  { await Task.Delay(1000); return "reviews"; }

    public async Task<string[]> OneByOne()
    {
        var orders = await GetOrders();
        var invoices = await GetInvoices();
        var reviews = await GetReviews();
        return [orders, invoices, reviews];
    }

    public async Task<string[]> Together()
    {
        var orders = GetOrders();     // started
        var invoices = GetInvoices(); // started
        var reviews = GetReviews();   // started
        return await Task.WhenAll(orders, invoices, reviews);
    }
}
