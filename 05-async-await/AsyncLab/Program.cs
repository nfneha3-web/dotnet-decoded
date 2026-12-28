using System.Diagnostics;
using AsyncLab;

if (args is ["void"])
{
    try
    {
        Mail.SendVoid();
        await Task.Delay(1000);
        Console.WriteLine("The app is still running.");
    }
    catch (Exception e)
    {
        Console.WriteLine($"Caught: {e.Message}");
    }
    return;
}

if (args is ["task"])
{
    try
    {
        await Mail.SendTask();
    }
    catch (Exception e)
    {
        Console.WriteLine($"Caught: {e.Message}");
    }
    Console.WriteLine("The app is still running.");
    return;
}

const int count = 200;
Console.WriteLine($"1. {count} requests, each waits 1 second");
var awaiting = await Requests.Send(count, Requests.Awaiting);
Console.WriteLine($"   await      {awaiting.Seconds,4:0.0} s   {awaiting.Threads,3} threads");
var blocking = await Requests.Send(count, Requests.Blocking);
Console.WriteLine($"   blocking   {blocking.Seconds,4:0.0} s   {blocking.Threads,3} threads");

Console.WriteLine();
Console.WriteLine("2. Three calls, 1 second each");
var dashboard = new Dashboard();
var clock = Stopwatch.StartNew();
await dashboard.OneByOne();
Console.WriteLine($"   one by one   {clock.Elapsed.TotalSeconds:0.0} s");
clock.Restart();
await dashboard.Together();
Console.WriteLine($"   together     {clock.Elapsed.TotalSeconds:0.0} s");
