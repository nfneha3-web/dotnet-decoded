using JwtDemo.Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// The key comes from user secrets or an environment variable. Never from Git.
var keyText = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing. See README.md to create one.");
var key = new SymmetricSecurityKey(Convert.FromBase64String(keyText));

builder.Services.AddSingleton(new TokenService(key));
builder.Services.AddSingleton<DemoUsers>();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;   // keep the short names: "sub", "role"
        options.TokenValidationParameters = new TokenValidationParameters
        {
            IssuerSigningKey = key,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ValidIssuer = TokenService.Issuer,
            ValidAudience = TokenService.Audience,
            ClockSkew = TimeSpan.FromSeconds(30),   // the default is 5 minutes
            NameClaimType = "sub",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("admin"));

var app = builder.Build();

app.UseAuthentication();   // who are you?      fails with 401
app.UseAuthorization();    // are you allowed?  fails with 403

app.MapPost("/login", (LoginRequest request, DemoUsers users, TokenService tokens) =>
{
    var user = users.CheckPassword(request.UserName, request.Password);
    if (user is null) return Results.Unauthorized();

    var token = tokens.CreateToken(user.Name, user.Role, DateTime.UtcNow.AddMinutes(15));
    return Results.Ok(new { token });
});

app.MapGet("/me", (HttpContext context) => $"Hello, {context.User.Identity!.Name}")
    .RequireAuthorization();

app.MapGet("/admin", () => "Welcome to the admin area")
    .RequireAuthorization("AdminOnly");

app.Run();

record LoginRequest(string UserName, string Password);
