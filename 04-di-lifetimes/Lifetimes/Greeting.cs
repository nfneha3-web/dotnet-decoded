namespace Lifetimes;

// Who is asking? Read once, from the current request.
public class CurrentUser(IHttpContextAccessor http)
{
    public string Name { get; } =
        http.HttpContext?.Request.Headers["X-User"].ToString() ?? "nobody";
}

public class Greeter(CurrentUser user)
{
    public string Hello() => $"Hello {user.Name}";
}

// A singleton that needs a scoped service: it opens a scope for each piece of work.
public class NightlyJob(IServiceScopeFactory scopes)
{
    public int Run()
    {
        using var scope = scopes.CreateScope();
        var tray = scope.ServiceProvider
            .GetRequiredService<Tray>();
        return tray.Number;
    }
}
