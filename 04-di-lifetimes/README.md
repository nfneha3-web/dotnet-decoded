# Singleton, scoped or transient?

A small ASP.NET Core app that shows the three service lifetimes, and the bug you get when a singleton keeps a scoped service.

1. See all four parts: `dotnet run --project Lifetimes`
2. Run the tests: `dotnet test`

| Lifetime | You get a new one | In the demo |
|---|---|---|
| Singleton | once per app | `CoffeeMachine` |
| Scoped | once per web request | `Tray` |
| Transient | every time a class asks for it | `Napkin` |

## The bug

`Greeter` is a singleton, but it needs `CurrentUser`, which is scoped. The singleton keeps the first user it gets, so Omar sees "Hello Sara".

- In **Development**, the app refuses to start: "Cannot consume scoped service".
- In every other environment, ASP.NET Core doesn't check this by default, so the bug runs silently.

Fix it by making `Greeter` scoped. If a class must stay a singleton, let it open its own scope, as `NightlyJob` does in `Greeting.cs`.

To run the same check in every environment:

```csharp
builder.Host.UseDefaultServiceProvider(o =>
{
    o.ValidateScopes = true;
    o.ValidateOnBuild = true;
});
```

The `X-User` header is only there to keep the demo short. Never trust a header like this in a real app: use authentication.
