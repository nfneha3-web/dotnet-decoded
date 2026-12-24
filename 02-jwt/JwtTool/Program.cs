using System.Security.Cryptography;
using JwtTool;

switch (args)
{
    case ["new-key"]:
        Console.WriteLine(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
        break;

    case ["read", var token]:
        var (header, payload) = TokenPeek.Read(token);
        Console.WriteLine($"Header:  {header}");
        Console.WriteLine($"Payload: {payload}");
        break;

    case ["change-role", var token, var role]:
        Console.WriteLine(TokenPeek.ChangeRole(token, role));
        break;

    default:
        Console.WriteLine("Commands: new-key | read <token> | change-role <token> <role>");
        break;
}
