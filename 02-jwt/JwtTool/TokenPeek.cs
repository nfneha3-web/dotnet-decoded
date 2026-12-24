using System.Buffers.Text;
using System.Text;
using System.Text.Json.Nodes;

namespace JwtTool;

public static class TokenPeek
{
    // Reads a token WITHOUT any key. That is the point of the video.
    public static (string Header, string Payload) Read(string token)
    {
        var parts = token.Split('.');
        return (Decode(parts[0]), Decode(parts[1]));
    }

    // Changes the role but keeps the old signature, like a naive attacker.
    public static string ChangeRole(string token, string newRole)
    {
        var parts = token.Split('.');
        var payload = JsonNode.Parse(Decode(parts[1]))!;
        payload["role"] = newRole;

        return $"{parts[0]}.{Encode(payload.ToJsonString())}.{parts[2]}";
    }

    public static string Encode(string text) => Base64Url.EncodeToString(Encoding.UTF8.GetBytes(text));

    private static string Decode(string part) => Encoding.UTF8.GetString(Base64Url.DecodeFromChars(part));
}
