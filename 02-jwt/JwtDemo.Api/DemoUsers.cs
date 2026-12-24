using Microsoft.AspNetCore.Identity;

namespace JwtDemo.Api;

public record DemoUser(string Name, string Role, string PasswordHash);

// Demo only. A real app uses ASP.NET Core Identity or an identity provider.
public class DemoUsers
{
    private readonly PasswordHasher<string> _hasher = new();
    private readonly DemoUser[] _users;

    public DemoUsers() => _users =
    [
        new("sam", "user", _hasher.HashPassword("sam", "demo-sam")),
        new("alex", "admin", _hasher.HashPassword("alex", "demo-alex"))
    ];

    public DemoUser? CheckPassword(string name, string password)
    {
        var user = _users.FirstOrDefault(u => u.Name == name);
        if (user is null) return null;

        var result = _hasher.VerifyHashedPassword(name, user.PasswordHash, password);
        return result == PasswordVerificationResult.Failed ? null : user;
    }
}
