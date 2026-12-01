using System.Globalization;
using Grimoire.Models;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace Grimoire;

public sealed partial class LedgerPage : Page
{
    public LedgerPage()
    {
        this.InitializeComponent();
        KindPicker.SelectedIndex = 0; // Expense
        EntryDate.Date = DateTimeOffset.Now;
        Refresh();
    }

    private void Refresh()
    {
        var income = Store.Entries.Where(e => e.Kind == EntryKind.Income).Sum(e => e.FinalTotal);
        var expenses = Store.Entries.Where(e => e.Kind == EntryKind.Expense).Sum(e => e.Amount);

        IncomeText.Text = income.ToString("C");
        ExpensesText.Text = expenses.ToString("C");
        BalanceText.Text = (income - expenses).ToString("C");

        EmptyText.Visibility = Store.Entries.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

        // Newest first.
        EntriesControl.ItemsSource = null;
        EntriesControl.ItemsSource = Store.Entries.OrderByDescending(e => e.Date).ToList();
    }

    private void AddEntry(object sender, RoutedEventArgs e)
    {
        var date = EntryDate.Date;

        if (KindPicker.SelectedIndex == 0)
        {
            // Expense: date, purchased from, amount, category
            if (!TryParseAmount(AmountBox.Text, out var amount) || amount <= 0)
            {
                AmountBox.Focus(FocusState.Programmatic);
                return;
            }

            Store.Entries.Add(new LedgerEntry
            {
                Kind = EntryKind.Expense,
                Date = date,
                Amount = amount,
                PurchasedFrom = PurchasedFromBox.Text.Trim(),
                Category = CategoryBox.Text.Trim(),
            });

            PurchasedFromBox.Text = "";
            AmountBox.Text = "";
            CategoryBox.Text = "";
        }
        else
        {
            // Income: date, event, booth fee, other cost, final total
            if (!TryParseAmount(FinalTotalBox.Text, out var total) || total < 0)
            {
                FinalTotalBox.Focus(FocusState.Programmatic);
                return;
            }

            var boothFee = TryParseAmount(BoothFeeBox.Text, out var booth) ? booth : 0m;
            var otherCost = TryParseAmount(OtherCostBox.Text, out var other) ? other : 0m;

            Store.Entries.Add(new LedgerEntry
            {
                Kind = EntryKind.Income,
                Date = date,
                Event = EventBox.Text.Trim(),
                BoothFee = boothFee,
                OtherCost = otherCost,
                FinalTotal = total,
            });

            EventBox.Text = "";
            BoothFeeBox.Text = "";
            OtherCostBox.Text = "";
            FinalTotalBox.Text = "";
        }

        Store.SaveLedger();
        Refresh();
    }

    /// <summary>Parses "12.50" and "12,50" the same way regardless of device culture.</summary>
    private static bool TryParseAmount(string text, out decimal value)
    {
        var raw = text.Trim().Replace(',', '.');
        return decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
    }

    /// <summary>The × on an entry deletes it — after confirmation.</summary>
    private async void DeleteEntry(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).DataContext is LedgerEntry entry
            && await Confirm.DeleteAsync(XamlRoot,
                "Delete this entry?",
                $"“{entry.SummaryName}” ({entry.AmountText}) will be removed from the ledger."))
        {
            Store.Entries.Remove(entry);
            Store.SaveLedger();
            Refresh();
        }
    }

    /// <summary>Enter in any visible field adds the entry.</summary>
    private void Field_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            e.Handled = true;
            AddEntry(sender, e);
        }
    }

    /// <summary>Swaps the visible field set when Expense / Income changes.</summary>
    private void KindChanged(object sender, SelectionChangedEventArgs e)
    {
        var expense = KindPicker.SelectedIndex == 0;
        ExpensePanel.Visibility = expense ? Visibility.Visible : Visibility.Collapsed;
        IncomePanel.Visibility = expense ? Visibility.Collapsed : Visibility.Visible;
    }

    private void GoBack(object sender, RoutedEventArgs e) => Frame.GoBack();
}
