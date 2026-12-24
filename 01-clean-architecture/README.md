# Clean Architecture demo (.NET 10)

A small order API with one business rule: **a shipped order cannot be cancelled.** You can swap the database by changing one line.

| Project | Layer | What is inside |
|---|---|---|
| `CleanShop.Domain` | Domain | `Order` and its rules. No packages, no references. |
| `CleanShop.Application` | Application | One handler per action, and `IOrderRepository` |
| `CleanShop.Infrastructure` | Infrastructure | EF Core with SQLite, and an in-memory version |
| `CleanShop.Api` | API | Endpoints and setup |
| `CleanShop.Tests` | Tests | The rules, and a check that inner layers stay independent |
| `Before` | None | The same feature with everything in one place, to compare |

## Run it

1. Start the API: `dotnet run --project CleanShop.Api --launch-profile http`
2. In a second terminal: `powershell -ExecutionPolicy Bypass -File demo.ps1` and press Enter for each step.

You can also send the requests in `CleanShop.Api/requests.http` from Visual Studio.

Run the tests with `dotnet test`.

## Swap the database

In `CleanShop.Api/Program.cs`, comment out `AddInMemoryStorage()` and uncomment `AddSqliteStorage(...)`. Orders now survive a restart. To check, use the id that the demo printed:

`powershell -ExecutionPolicy Bypass -File demo.ps1 -OrderId THE-ID`

## Try to break the design

Add `using CleanShop.Infrastructure;` to `CleanShop.Domain/Order.cs` and build. The compiler refuses with error CS0234.
