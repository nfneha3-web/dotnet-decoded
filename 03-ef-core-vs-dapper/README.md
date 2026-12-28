# EF Core vs Dapper, measured

The same reads written with EF Core and with Dapper, tested to return the same data, then measured.

1. Count the SQL queries: `dotnet run --project OrderLab`
2. Run the tests: `dotnet test`
3. Measure on your PC (about two minutes): `dotnet run -c Release --project OrderLab -- bench`

## Results from the video

Intel Core Ultra 7 255H, .NET 10, SQLite file with 10,000 orders. 1,000 us = 1 ms.

| Read | EF Core | EF Core, improved | Dapper |
|---|---|---|---|
| 1 order | 43 us | | 6 us |
| 1,000 orders | 997 us | 631 us (`AsNoTracking`) | 678 us |
| 100 orders with customer names | 2,153 us (101 queries) | 104 us (1 query) | 60 us |

Every measurement opens a new `DbContext` or connection, like one web request.

**Your numbers will be different.** SQLite runs inside the app, so there is no network time here. With a database server, every query costs more, which makes 101 queries worse and makes the small differences matter less.
