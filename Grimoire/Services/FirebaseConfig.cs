namespace Grimoire.Services;

/// <summary>
/// Firebase project constants. ProjectId is fixed; ApiKey is the publishable
/// web API key (ships inside every Firebase client by design, not a secret).
/// </summary>
public static class FirebaseConfig
{
    public const string ProjectId = "cozy-craft-coven-grimoire";

    /// <summary>Publishable web API key (ships in every Firebase client by design).</summary>
    public static string ApiKey = "AIzaSyDXjn8OjaAZMSp6kGRaJBnd5LgyGimNxmk";

    public static bool IsConfigured => !string.IsNullOrWhiteSpace(ApiKey);
}
