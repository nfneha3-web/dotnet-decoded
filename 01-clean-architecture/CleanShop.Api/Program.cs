using CleanShop.Application;
using CleanShop.Domain;
using CleanShop.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// The one line we swap in the video:
builder.Services.AddInMemoryStorage();
// builder.Services.AddSqliteStorage("Data Source=shop.db");

builder.Services.AddScoped<PlaceOrderHandler>();
builder.Services.AddScoped<ShipOrderHandler>();
builder.Services.AddScoped<CancelOrderHandler>();
builder.Services.AddScoped<GetOrderHandler>();

var app = builder.Build();

// A broken business rule becomes a clear 422 response, in one place.
app.Use(async (context, next) =>
{
    try
    {
        await next(context);
    }
    catch (DomainException ex)
    {
        await Results.Problem(ex.Message, statusCode: 422).ExecuteAsync(context);
    }
});

app.MapPost("/orders", async (PlaceOrderRequest request, PlaceOrderHandler handler, CancellationToken ct) =>
{
    var id = await handler.HandleAsync(request.CustomerEmail, request.Total, ct);
    return Results.Created($"/orders/{id}", new { id });
});

app.MapGet("/orders/{id:guid}", async (Guid id, GetOrderHandler handler, CancellationToken ct) =>
    await handler.HandleAsync(id, ct) is { } order ? Results.Ok(order) : Results.NotFound());

app.MapPost("/orders/{id:guid}/ship", async (Guid id, ShipOrderHandler handler, CancellationToken ct) =>
    await handler.HandleAsync(id, ct) ? Results.NoContent() : Results.NotFound());

app.MapPost("/orders/{id:guid}/cancel", async (Guid id, CancelOrderHandler handler, CancellationToken ct) =>
    await handler.HandleAsync(id, ct) ? Results.NoContent() : Results.NotFound());

app.Run();

record PlaceOrderRequest(string CustomerEmail, decimal Total);
