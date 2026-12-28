using System.Net.Http.Json;
using Lifetimes;

Console.WriteLine("1. Two requests, two classes in each");
await using (var app = Shop.Build("Production", ServiceLifetime.Scoped))
{
    await app.StartAsync();
    using var http = app.Client();
    for (var i = 1; i <= 2; i++)
    {
        var (barista, cashier) = (await http.GetFromJsonAsync<Order>("/order"))!;
        Console.WriteLine($"   Request {i}    Barista  Cashier");
        Console.WriteLine($"   Singleton    #{barista.Machine}       #{cashier.Machine}");
        Console.WriteLine($"   Scoped       #{barista.Tray}       #{cashier.Tray}");
        Console.WriteLine($"   Transient    #{barista.Napkin}       #{cashier.Napkin}");
    }
}

Console.WriteLine();
Console.WriteLine("2. Greeter is a singleton, in Production");
await Greet(ServiceLifetime.Singleton);

Console.WriteLine();
Console.WriteLine("3. The same code, in Development");
try
{
    await using var app = Shop.Build("Development", ServiceLifetime.Singleton);
    Console.WriteLine("   The app started.");
}
catch (Exception e)
{
    Console.WriteLine("   The app does not start:");
    var message = e.GetBaseException().Message.Replace("Lifetimes.", "");
    Console.WriteLine("   " + message[message.IndexOf("Cannot")..].Replace(" from ", "\n   from "));
}

Console.WriteLine();
Console.WriteLine("4. Greeter is scoped, in Production");
await Greet(ServiceLifetime.Scoped);

static async Task Greet(ServiceLifetime lifetime)
{
    await using var app = Shop.Build("Production", lifetime);
    await app.StartAsync();
    using var http = app.Client();
    foreach (var user in new[] { "Sara", "Omar" })
        Console.WriteLine($"   {user} asks  ->  {await http.HelloAs(user)}");
}
