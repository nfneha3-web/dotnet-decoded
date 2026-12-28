using System.Diagnostics;
using AsyncLab;

public class AsyncTests
{
    [Fact]
    public async Task Both_ways_return_the_same_data()
    {
        var dashboard = new Dashboard();
        Assert.Equal(await dashboard.OneByOne(), await dashboard.Together());
    }

    [Fact]
    public async Task Together_is_faster_than_one_by_one()
    {
        var dashboard = new Dashboard();
        var clock = Stopwatch.StartNew();
        await dashboard.Together();
        var together = clock.Elapsed;
        clock.Restart();
        await dashboard.OneByOne();
        Assert.True(together < clock.Elapsed);
    }

    [Fact]
    public async Task Awaiting_a_task_lets_you_catch_its_error()
    {
        var error = await Assert.ThrowsAsync<Exception>(Mail.SendTask);
        Assert.Equal("The mail server is down", error.Message);
    }

    [Theory]
    [InlineData("void", false)] // the app crashes
    [InlineData("task", true)]
    public async Task App_survives_the_error(string how, bool survives)
    {
        var start = new ProcessStartInfo("dotnet", [typeof(Mail).Assembly.Location, how])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        using var app = Process.Start(start)!;
        var output = app.StandardOutput.ReadToEndAsync();
        var errors = app.StandardError.ReadToEndAsync();
        await app.WaitForExitAsync();
        Assert.Equal(survives, app.ExitCode == 0);
        Assert.Equal(survives, (await output).Contains("The app is still running."));
        Assert.Equal(!survives, (await errors).Contains("Unhandled exception"));
    }
}
