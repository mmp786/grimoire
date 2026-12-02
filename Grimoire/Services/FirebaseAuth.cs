using System.Text.Json;
using System.Text.Json.Serialization;

namespace Grimoire.Services;

/// <summary>The signed-in user's session. Lives in memory; persisted only when Remember me is on.</summary>
public sealed class FirebaseSession
{
    public string IdToken { get; set; } = "";
    public string RefreshToken { get; set; } = "";
    public DateTimeOffset ExpiresAt { get; set; }
    public string Email { get; set; } = "";
}

/// <summary>
/// Firebase Authentication via the identitytoolkit REST API — no JS SDK.
/// Tokens: id token expires in 1h (refreshed during the run); the refresh
/// token is persisted to localStorage only when the user asked to be remembered.
/// </summary>
public static class FirebaseAuth
{
    private const string SessionKey = "grimoire.v1.session";
    private static readonly HttpClient Http = new();

    /// <summary>The in-memory session — null means logged out.</summary>
    public static FirebaseSession? Current { get; private set; }

    public static bool IsSignedIn => Current is not null;

    public sealed class AuthResult
    {
        public bool Ok { get; init; }
        public string Error { get; init; } = "";
    }

    /// <summary>Email + password sign-in. Persists the session when rememberMe is set.</summary>
    public static async Task<AuthResult> SignInAsync(string email, string password, bool rememberMe)
    {
        if (!FirebaseConfig.IsConfigured)
        {
            return new AuthResult { Error = "App is not configured yet (missing API key)." };
        }

        try
        {
            var url = $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={FirebaseConfig.ApiKey}";
            var body = JsonSerializer.Serialize(new { email, password, returnSecureToken = true });
            using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
            using var resp = await Http.PostAsync(url, content);
            var json = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                return new AuthResult { Error = FriendlyAuthError(json) };
            }

            var parsed = JsonSerializer.Deserialize<SignInResponse>(json);
            if (parsed is null || string.IsNullOrEmpty(parsed.IdToken))
            {
                return new AuthResult { Error = "Sign-in failed — unexpected response." };
            }

            Current = new FirebaseSession
            {
                IdToken = parsed.IdToken,
                RefreshToken = parsed.RefreshToken ?? "",
                ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(double.Parse(parsed.ExpiresIn ?? "3600")),
                Email = parsed.Email ?? email,
            };

            if (rememberMe)
            {
                BrowserStorage.SetItem(SessionKey, JsonSerializer.Serialize(Current));
            }
            else
            {
                BrowserStorage.RemoveItem(SessionKey);
            }

            return new AuthResult { Ok = true };
        }
        catch (Exception)
        {
            return new AuthResult { Error = "Could not reach the sign-in service. Check your connection." };
        }
    }

    /// <summary>Restores a remembered session at app start (refresh token → fresh id token).</summary>
    public static async Task<bool> TryRestoreAsync()
    {
        try
        {
            var json = BrowserStorage.GetItem(SessionKey);
            if (string.IsNullOrEmpty(json)) return false;

            var saved = JsonSerializer.Deserialize<FirebaseSession>(json);
            if (saved is null || string.IsNullOrEmpty(saved.RefreshToken)) return false;

            var url = $"https://securetoken.googleapis.com/v1/token?key={FirebaseConfig.ApiKey}";
            var body = $"grant_type=refresh_token&refresh_token={Uri.EscapeDataString(saved.RefreshToken)}&key={FirebaseConfig.ApiKey}";
            using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/x-www-form-urlencoded");
            using var resp = await Http.PostAsync(url, content);
            if (!resp.IsSuccessStatusCode)
            {
                BrowserStorage.RemoveItem(SessionKey);
                return false;
            }

            var json2 = await resp.Content.ReadAsStringAsync();
            var parsed = JsonSerializer.Deserialize<RefreshResponse>(json2);
            if (parsed is null || string.IsNullOrEmpty(parsed.IdToken)) return false;

            Current = new FirebaseSession
            {
                IdToken = parsed.IdToken,
                RefreshToken = saved.RefreshToken,
                ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(double.Parse(parsed.ExpiresIn ?? "3600")),
                Email = saved.Email,
            };
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public static void SignOut()
    {
        Current = null;
        BrowserStorage.RemoveItem(SessionKey);
    }

    private static string FriendlyAuthError(string json)
    {
        if (json.Contains("EMAIL_NOT_FOUND") || json.Contains("INVALID_PASSWORD") || json.Contains("INVALID_LOGIN_CREDENTIALS"))
            return "Email or password is incorrect.";
        if (json.Contains("INVALID_EMAIL"))
            return "That email address doesn't look right.";
        if (json.Contains("USER_DISABLED"))
            return "This account has been disabled.";
        if (json.Contains("TOO_MANY_ATTEMPTS"))
            return "Too many attempts — try again in a few minutes.";
        return "Sign-in failed. Try again.";
    }

    private sealed class SignInResponse
    {
        [JsonPropertyName("idToken")] public string? IdToken { get; set; }
        [JsonPropertyName("refreshToken")] public string? RefreshToken { get; set; }
        [JsonPropertyName("expiresIn")] public string? ExpiresIn { get; set; }
        [JsonPropertyName("email")] public string? Email { get; set; }
    }

    private sealed class RefreshResponse
    {
        [JsonPropertyName("id_token")] public string? IdToken { get; set; }
        [JsonPropertyName("expires_in")] public string? ExpiresIn { get; set; }
    }
}
