# JWT demo (.NET 10)

Small API that shows how JWT login works, plus a tool that reads and changes tokens.

## Run it

1. Create a signing key: `dotnet run --project JwtTool -- new-key`
2. Save it outside Git: `dotnet user-secrets set "Jwt:Key" "PASTE-THE-KEY" --project JwtDemo.Api`
3. Start the API: `dotnet run --project JwtDemo.Api --launch-profile http`
4. In a second terminal: `powershell -ExecutionPolicy Bypass -File demo.ps1` and press Enter for each step.

Run the tests with `dotnet test`. They create their own key.

Demo users: `sam` / `demo-sam` (user) and `alex` / `demo-alex` (admin).

This is teaching code. For real users, use ASP.NET Core Identity or an identity provider.
