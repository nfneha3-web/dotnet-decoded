# Async and await: what really happens

What `await` does with your threads, how to run calls together, and why `async void` can crash an app.

1. Measure both parts (about 30 seconds): `dotnet run --project AsyncLab`
2. Crash the app with `async void`: `dotnet run --project AsyncLab -- void`
3. The same error with `async Task`: `dotnet run --project AsyncLab -- task`
4. Run the tests: `dotnet test`

## Results from the video

Intel Core Ultra 7 255H (16 cores), .NET 10. Three runs gave the same picture.

| Test | Time | Most threads |
|---|---|---|
| 200 requests, `await` | 1.0 s | 15 |
| 200 requests, `.Wait()` | 26.3 s | 201 |
| 3 calls, one by one | 3.0 s | |
| 3 calls, `Task.WhenAll` | 1.0 s | |

**Your numbers will be different.** `Task.Delay` stands in for a slow database or web service, and all 200 requests arrive at the same moment, which is a hard test.

Why is blocking so slow? .NET starts with about one thread per CPU core. Every blocked request holds one. When an answer arrives, a free thread is needed to pass it on, but all of them are waiting, and .NET adds new threads slowly.

## Good to know

- `await` doesn't make one call faster. It frees the thread while you wait.
- Use `Task.WhenAll` only for calls that don't depend on each other. Don't run two queries at once on the same EF Core `DbContext`: it doesn't support that.
- `async` helps when you wait for something outside your app. It doesn't help with heavy calculations.
