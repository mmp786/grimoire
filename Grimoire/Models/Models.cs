using System.Text.Json.Serialization;

namespace Grimoire.Models;

public class TodoItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Text { get; set; } = "";
    public bool Done { get; set; }

    /// <summary>Optional reminder: a date the item is due. Null = no reminder.</summary>
    public DateTimeOffset? Due { get; set; }

    /// <summary>Small status line shown under the item text ("due today", "⚠ overdue"...).</summary>
    [JsonIgnore]
    public string DueText
    {
        get
        {
            if (Due is null) return "";
            var due = Due.Value.LocalDateTime.Date;
            var today = DateTime.Today;
            if (Done) return $"due {due:dd MMM}";
            if (due < today) return $"⚠ overdue (was {due:dd MMM})";
            if (due == today) return "due today";
            return $"due {due:dd MMM}";
        }
    }
}

public class TodoList
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public List<TodoItem> Items { get; set; } = new();

    /// <summary>Progress badge on the task-lists screen, e.g. "3/5".</summary>
    [JsonIgnore]
    public string Progress => Items.Count == 0 ? "" : $"{Items.Count(i => i.Done)}/{Items.Count}";
}

public enum EntryKind
{
    Income,
    Expense,
}

public class LedgerEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset Date { get; set; } = DateTimeOffset.Now;
    public EntryKind Kind { get; set; }

    // Expense fields
    public string PurchasedFrom { get; set; } = "";
    public decimal Amount { get; set; }
    public string Category { get; set; } = "";

    // Income fields
    public string Event { get; set; } = "";
    public decimal BoothFee { get; set; }
    public decimal OtherCost { get; set; }
    public decimal FinalTotal { get; set; }

    /// <summary>Headline name: the vendor for expenses, the event for income.</summary>
    [JsonIgnore]
    public string SummaryName => Kind == EntryKind.Expense
        ? (string.IsNullOrWhiteSpace(PurchasedFrom) ? "Expense" : PurchasedFrom)
        : (string.IsNullOrWhiteSpace(Event) ? "Income" : Event);

    /// <summary>The money figure: expense amount or income final total.</summary>
    [JsonIgnore]
    public string AmountText => (Kind == EntryKind.Expense ? Amount : FinalTotal).ToString("C");

    /// <summary>Second line: date, then category (expense) or booth/other costs (income).</summary>
    [JsonIgnore]
    public string DisplayLine => Kind == EntryKind.Expense
        ? (string.IsNullOrWhiteSpace(Category)
            ? Date.ToString("dd MMM yyyy")
            : $"{Date:dd MMM yyyy} · {Category}")
        : $"{Date:dd MMM yyyy} · booth {BoothFee:C} · other {OtherCost:C}";
}
