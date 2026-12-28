namespace Lifetimes;

// Each class counts how many times it was created.
public class CoffeeMachine
{
    static int created;
    public int Number { get; } = Interlocked.Increment(ref created);
}

public class Tray
{
    static int created;
    public int Number { get; } = Interlocked.Increment(ref created);
}

public class Napkin
{
    static int created;
    public int Number { get; } = Interlocked.Increment(ref created);
}

// Two classes that need the same three things.
public record Barista(CoffeeMachine Machine, Tray Tray, Napkin Napkin);
public record Cashier(CoffeeMachine Machine, Tray Tray, Napkin Napkin);
