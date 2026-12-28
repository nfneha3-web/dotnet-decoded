using System.Diagnostics;

namespace AsyncLab;

public static class Requests
{
    // The thread waits too, and can do nothing else.
    public static Task Blocking()
    {
        Task.Delay(1000).Wait();
        return Task.CompletedTask;
    }

    // The thread is free while we wait.
    public static async Task Awaiting()
    {
        await Task.Delay(1000);
    }

    // Send many requests at once. How long until all are done?
    public static async Task<(double Seconds, int Threads)> Send(
        int count, Func<Task> request)
    {
        var most = 0;
        var clock = Stopwatch.StartNew();
        var all = Task.WhenAll(Enumerable.Range(0, count)
            .Select(_ => Task.Run(request)));

        // Watch from a separate thread, so that we don't disturb the others.
        var watcher = new Thread(() =>
        {
            while (!all.IsCompleted)
            {
                most = Math.Max(most, ThreadPool.ThreadCount);
                Thread.Sleep(20);
            }
        });
        watcher.Start();
        await all;
        var seconds = clock.Elapsed.TotalSeconds;
        watcher.Join();
        return (seconds, most);
    }
}
