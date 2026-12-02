using System.Text.Json.Serialization;
using Grimoire.Models;

namespace Grimoire.Services;

// ===============================================================
// Source-generated JSON layer.
//
// Release/AOT builds disable reflection-based System.Text.Json
// (JsonSerializerIsReflectionDisabled), so EVERY serialize/deserialize
// must go through GrimoireJsonContext below. Reflection paths work in
// Debug and throw at runtime in Release — do not reintroduce them.
// ===============================================================

internal sealed class SignInRequest
{
    [JsonPropertyName("email")] public string Email { get; set; } = "";
    [JsonPropertyName("password")] public string Password { get; set; } = "";
    [JsonPropertyName("returnSecureToken")] public bool ReturnSecureToken { get; set; } = true;
}

internal sealed class SignInResponse
{
    [JsonPropertyName("idToken")] public string? IdToken { get; set; }
    [JsonPropertyName("refreshToken")] public string? RefreshToken { get; set; }
    [JsonPropertyName("expiresIn")] public string? ExpiresIn { get; set; }
    [JsonPropertyName("email")] public string? Email { get; set; }
}

internal sealed class RefreshResponse
{
    [JsonPropertyName("id_token")] public string? IdToken { get; set; }
    [JsonPropertyName("expires_in")] public string? ExpiresIn { get; set; }
}

[JsonSerializable(typeof(SignInRequest))]
[JsonSerializable(typeof(SignInResponse))]
[JsonSerializable(typeof(RefreshResponse))]
[JsonSerializable(typeof(FirebaseSession))]
[JsonSerializable(typeof(List<TodoList>))]
[JsonSerializable(typeof(List<LedgerEntry>))]
internal partial class GrimoireJsonContext : JsonSerializerContext
{
}
