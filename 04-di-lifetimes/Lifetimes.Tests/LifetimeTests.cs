using System.Net.Http.Json;
using Lifetimes;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

public class LifetimeTests
{
    static async Task<(Order First, Order Second)> TwoRequests()
    {
        await using var app = Shop.Build("Production", ServiceLifetime.Scoped);
        await app.StartAsync();
        using var http = app.Client();
        return ((await http.GetFromJsonAsync<Order>("/order"))!,
                (await http.GetFromJsonAsync<Order>("/order"))!);
    }

    [Fact]
    public async Task Singleton_is_the_same_everywhere()
    {
        var (first, second) = await TwoRequests();
        Assert.Equal(first.Barista.Machine, first.Cashier.Machine);
        Assert.Equal(first.Barista.Machine, second.Barista.Machine);
    }

    [Fact]
    public async Task Scoped_is_shared_inside_one_request_only()
    {
        var (first, second) = await TwoRequests();
        Assert.Equal(first.Barista.Tray, first.Cashier.Tray);
        Assert.NotEqual(first.Barista.Tray, second.Barista.Tray);
    }

    [Fact]
    public async Task Transient_is_new_every_time()
    {
        var (first, _) = await TwoRequests();
        Assert.NotEqual(first.Barista.Napkin, first.Cashier.Napkin);
    }

    [Theory]
    [InlineData(ServiceLifetime.Singleton, "Hello Sara")] // the bug: Omar sees Sara
    [InlineData(ServiceLifetime.Scoped, "Hello Omar")]
    public async Task Second_user_sees(ServiceLifetime greeter, string expected)
    {
        await using var app = Shop.Build("Production", greeter);
        await app.StartAsync();
        using var http = app.Client();
        Assert.Equal("Hello Sara", await http.HelloAs("Sara"));
        Assert.Equal(expected, await http.HelloAs("Omar"));
    }

    [Theory]
    [InlineData("Development", false)]
    [InlineData("Production", true)]
    public void App_refuses_to_start_with_the_bug(string environment, bool alwaysCheck)
    {
        var error = Assert.ThrowsAny<Exception>(() =>
            Shop.Build(environment, ServiceLifetime.Singleton, alwaysCheck));
        Assert.Contains("Cannot consume scoped service", error.GetBaseException().Message);
    }

    [Fact]
    public async Task Singleton_can_open_its_own_scope()
    {
        await using var app = Shop.Build("Development", ServiceLifetime.Scoped);
        var job = app.Services.GetRequiredService<NightlyJob>();
        Assert.NotEqual(job.Run(), job.Run());
    }
}
