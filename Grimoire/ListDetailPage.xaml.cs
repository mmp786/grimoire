using Grimoire.Models;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace Grimoire;

public sealed partial class ListDetailPage : Page
{
    private TodoList? _list;

    public ListDetailPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        _list = e.Parameter is Guid id
            ? Store.Lists.FirstOrDefault(l => l.Id == id)
            : null;

        if (_list is null)
        {
            Frame.GoBack();
            return;
        }

        ListTitle.Text = _list.Name;
        RefreshItems();
    }

    private void RefreshItems()
    {
        EmptyText.Visibility = _list!.Items.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        ItemsControl.ItemsSource = null;
        ItemsControl.ItemsSource = _list.Items;
    }

    private void ToggleDone(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).DataContext is TodoItem item && sender is CheckBox check)
        {
            item.Done = check.IsChecked == true;
            Store.SaveTodos();
        }
    }

    /// <summary>The × on an item deletes it — after confirmation.</summary>
    private async void DeleteItem(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).DataContext is TodoItem item
            && await Confirm.DeleteAsync(XamlRoot,
                "Delete this task?",
                $"“{item.Text}” will be removed from the list."))
        {
            _list!.Items.Remove(item);
            Store.SaveTodos();
            RefreshItems();
        }
    }

    private void AddItem(object sender, RoutedEventArgs e)
    {
        var text = NewItemName.Text.Trim();
        if (text.Length == 0 || _list is null) return;

        var item = new TodoItem { Text = text };
        if (DueToggle.IsChecked == true)
        {
            item.Due = DuePicker.Date;
        }

        _list.Items.Add(item);
        Store.SaveTodos();
        NewItemName.Text = "";
        RefreshItems();
    }

    private void DueChanged(object sender, RoutedEventArgs e)
        => DuePicker.IsEnabled = DueToggle.IsChecked == true;

    /// <summary>Enter in the "new task" box adds the task.</summary>
    private void Field_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            e.Handled = true;
            AddItem(sender, e);
        }
    }

    private void GoBack(object sender, RoutedEventArgs e) => Frame.GoBack();
}
