using System.Runtime.InteropServices.JavaScript;

namespace Grimoire.Services;

/// <summary>
/// Direct bindings to the browser's localStorage. Synchronous, and they work
/// both under the dev server and in the published app — no JS glue files needed.
/// </summary>
public static partial class BrowserStorage
{
    [JSImport("globalThis.window.localStorage.setItem")]
    public static partial void SetItem(string key, string value);

    [JSImport("globalThis.window.localStorage.getItem")]
    public static partial string? GetItem(string key);

    [JSImport("globalThis.window.localStorage.removeItem")]
    public static partial void RemoveItem(string key);
}
