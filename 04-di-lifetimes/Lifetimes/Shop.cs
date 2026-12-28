namespace Lifetimes;

public static class Shop
{
    public static WebApplication Build(string environment, ServiceLifetime greeter, bool alwaysCheck = false)
    {
        var builder = WebApplication.CreateBuilder(
            new WebApplicationOptions { EnvironmentName = environment });
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0"); // any free port
        if (alwaysCheck) CheckEverywhere(builder);
        var services = builder.Services;

        // The three lifetimes
        services.AddSingleton<CoffeeMachine>();
        services.AddScoped<Tray>();
        services.AddTransient<Napkin>();

        services.AddScoped<Barista>();
        services.AddScoped<Cashier>();
        services.AddSingleton<NightlyJob>();

        services.AddHttpContextAccessor();
        services.AddScoped<CurrentUser>();
        if (greeter == ServiceLifetime.Singleton)
            services.AddSingleton<Greeter>(); // the bug
        else
            services.AddScoped<Greeter>();    // the fix

        var app = builder.Build();
        app.MapGet("/order", (Barista barista, Cashier cashier) =>
            new Order(
                new(barista.Machine.Number, barista.Tray.Number, barista.Napkin.Number),
                new(cashier.Machine.Number, cashier.Tray.Number, cashier.Napkin.Number)));
        app.MapGet("/hello", (Greeter greeter) => greeter.Hello());
        return app;
    }

    // Do the Development check in every environment.
    static void CheckEverywhere(WebApplicationBuilder builder)
    {
        builder.Host.UseDefaultServiceProvider(options =>
        {
            options.ValidateScopes = true;
            options.ValidateOnBuild = true;
        });
    }

    public static async Task<string> HelloAs(this HttpClient http, string user)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/hello");
        request.Headers.Add("X-User", user);
        using var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public static HttpClient Client(this WebApplication app) =>
        new() { BaseAddress = new Uri(app.Urls.First()) };
}

// The numbers only: turning JSON back into CoffeeMachine objects would create new ones.
public record Seen(int Machine, int Tray, int Napkin);
public record Order(Seen Barista, Seen Cashier);
