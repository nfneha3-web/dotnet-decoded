# DotNet Decoded: video code

The code from the DotNet Decoded YouTube channel. Real-world .NET, explained visually. Each folder is a separate solution that belongs to one video.

| Folder | Topic | Video |
|---|---|---|
| [01-clean-architecture](01-clean-architecture) | Clean Architecture: swap the database by changing one line | [Watch](https://youtu.be/vUCU0SnzfaM) |
| [02-jwt](02-jwt) | What is inside a JWT, and what happens when you change it | [Watch](https://youtu.be/ZlbuC1k8Mn4) |
| [03-ef-core-vs-dapper](03-ef-core-vs-dapper) | EF Core vs Dapper, measured with BenchmarkDotNet | [Watch](https://youtu.be/IwsOtXoxtpY) |
| [04-di-lifetimes](04-di-lifetimes) | Singleton, scoped or transient, and the bug that shows the wrong user | [Watch](https://youtu.be/sy8fc2-2o3o) |
| [05-async-await](05-async-await) | What `await` does with your threads, measured | Coming soon |

## Run a demo

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Clone the repository to a short path such as `C:\code`, open a demo folder, and follow its README. To run the tests, use `dotnet test` in that folder.

The `demo.ps1` scripts need Windows. The APIs and tests also run on macOS and Linux.

## Good to know

- This is teaching code. It is kept small on purpose, and it is not ready for production.
- Found a mistake? Please open an issue.
- The code is free to use under the [MIT License](LICENSE).

This is an independent channel, not affiliated with Microsoft.
