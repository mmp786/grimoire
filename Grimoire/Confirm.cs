using Microsoft.UI.Xaml.Controls;
using Windows.System;

namespace Grimoire;

/// <summary>
/// Confirmation dialog for destructive actions. The Delete button is the
/// non-default one: pressing Enter/Escape cancels, so a stray keystroke
/// never confirms a delete.
/// </summary>
public static class Confirm
{
    public static async Task<bool> DeleteAsync(XamlRoot xamlRoot, string title, string message)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Title = title,
            Content = message,
            PrimaryButtonText = "Delete",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Close,
        };

        // A focused button would fire on Enter — steal focus to the dialog
        // itself and swallow activation keys. Destructive actions require a click.
        dialog.Opened += (_, _) => dialog.Focus(FocusState.Programmatic);
        dialog.KeyDown += (_, e) =>
        {
            if (e.Key is VirtualKey.Enter or VirtualKey.Space)
            {
                e.Handled = true;
            }
        };

        var result = await dialog.ShowAsync();
        return result == ContentDialogResult.Primary;
    }
}
