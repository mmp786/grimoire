using System.Text.Json;
using Grimoire.Models;
using Grimoire.Services;

namespace Grimoire;

/// <summary>
/// The app's entire state: task lists + ledger entries, persisted as JSON in the
/// browser's localStorage. Everything works offline; nothing leaves the device.
/// </summary>
public static class Store
{
    private const string TodosKey = "grimoire.v1.todos";
    private const string LedgerKey = "grimoire.v1.ledger";

    public static List<TodoList> Lists { get; private set; } = new();
    public static List<LedgerEntry> Entries { get; private set; } = new();

    /// <summary>Called once at startup, before the first page loads.</summary>
    public static void Load()
    {
        Lists = Read<List<TodoList>>(TodosKey) ?? new();
        Entries = Read<List<LedgerEntry>>(LedgerKey) ?? new();
    }

    public static void SaveTodos() => Write(TodosKey, Lists);
    public static void SaveLedger() => Write(LedgerKey, Entries);

    private static T? Read<T>(string key) where T : class
    {
        try
        {
            var json = BrowserStorage.GetItem(key);
            return string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<T>(json);
        }
        catch
        {
            // Corrupt data must never brick the app — start empty instead.
            return null;
        }
    }

    private static void Write<T>(string key, T value)
    {
        try
        {
            BrowserStorage.SetItem(key, JsonSerializer.Serialize(value));
        }
        catch
        {
            // localStorage can be full or blocked (private mode); the app keeps
            // running in memory even if persistence fails.
        }
    }
}
