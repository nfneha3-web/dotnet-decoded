using System.Buffers.Text;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using JwtDemo.Api;
using JwtTool;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.IdentityModel.Tokens;

namespace JwtDemo.Tests;

public class ApiFactory : WebApplicationFactory<TokenService>
{
    public byte[] Key { get; } = RandomNumberGenerator.GetBytes(32);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
        => builder.UseSetting("Jwt:Key", Convert.ToBase64String(Key));
}

public class JwtTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    private string Token(string role = "user", int expiresInMinutes = 15, byte[]? key = null)
        => new TokenService(new SymmetricSecurityKey(key ?? factory.Key))
            .CreateToken("sam", role, DateTime.UtcNow.AddMinutes(expiresInMinutes));

    private async Task<HttpStatusCode> GetAsync(string url, string? token)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (token is not null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return (await _client.SendAsync(request)).StatusCode;
    }

    [Fact]
    public async Task Login_returns_a_token_that_works()
    {
        var response = await _client.PostAsJsonAsync("/login", new { userName = "sam", password = "demo-sam" });
        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>();

        Assert.Equal(HttpStatusCode.OK, await GetAsync("/me", body!["token"]));
    }

    [Fact]
    public async Task Wrong_password_is_401()
    {
        var response = await _client.PostAsJsonAsync("/login", new { userName = "sam", password = "wrong" });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task No_token_is_401() => Assert.Equal(HttpStatusCode.Unauthorized, await GetAsync("/me", null));

    [Fact]
    public async Task Valid_token_without_the_role_is_403()
        => Assert.Equal(HttpStatusCode.Forbidden, await GetAsync("/admin", Token("user")));

    [Fact]
    public async Task Admin_token_is_200() => Assert.Equal(HttpStatusCode.OK, await GetAsync("/admin", Token("admin")));

    [Fact]
    public async Task Changed_role_is_401()
        => Assert.Equal(HttpStatusCode.Unauthorized, await GetAsync("/admin", TokenPeek.ChangeRole(Token("user"), "admin")));

    [Fact]
    public async Task Expired_token_is_401()
        => Assert.Equal(HttpStatusCode.Unauthorized, await GetAsync("/me", Token(expiresInMinutes: -2)));

    [Fact]
    public async Task Token_signed_with_another_key_is_401()
        => Assert.Equal(HttpStatusCode.Unauthorized, await GetAsync("/me", Token(key: RandomNumberGenerator.GetBytes(32))));

    [Fact]
    public async Task Token_with_alg_none_is_401()
    {
        var payload = Token("admin").Split('.')[1];
        var unsigned = $"{TokenPeek.Encode("""{"alg":"none","typ":"JWT"}""")}.{payload}.";

        Assert.Equal(HttpStatusCode.Unauthorized, await GetAsync("/admin", unsigned));
    }

    [Fact]
    public void Anyone_can_read_the_payload_without_a_key()
        => Assert.Contains("\"sub\":\"sam\"", TokenPeek.Read(Token()).Payload);

    [Fact]
    public void The_signature_is_an_HMAC_of_the_first_two_parts()
    {
        var parts = Token().Split('.');
        var hash = HMACSHA256.HashData(factory.Key, Encoding.ASCII.GetBytes($"{parts[0]}.{parts[1]}"));

        Assert.Equal(parts[2], Base64Url.EncodeToString(hash));
    }
}
