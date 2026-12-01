using Grimoire.Models;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Windows.UI.Text;

namespace Grimoire.Converters;

/// <summary>Expenses render green-red, income green.</summary>
public sealed class EntryKindToBrushConverter : IValueConverter
{
    private static readonly Brush ExpenseBrush = new SolidColorBrush(Color.FromArgb(255, 239, 83, 80));
    private static readonly Brush IncomeBrush = new SolidColorBrush(Color.FromArgb(255, 76, 175, 80));

    public object Convert(object value, Type targetType, object parameter, string language)
        => value is EntryKind.Expense ? ExpenseBrush : IncomeBrush;

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}

/// <summary>Checked items get a strikethrough.</summary>
public sealed class DoneToDecorationConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
        => value is true ? TextDecorations.Strikethrough : TextDecorations.None;

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();
}
