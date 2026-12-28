namespace AsyncLab;

public static class Mail
{
    // Nobody can await this, so nobody can catch its error.
    public static async void SendVoid()
    {
        await Task.Delay(100);
        throw new Exception("The mail server is down");
    }

    public static async Task SendTask()
    {
        await Task.Delay(100);
        throw new Exception("The mail server is down");
    }
}
