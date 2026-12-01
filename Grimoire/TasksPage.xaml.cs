using Grimoire.Models;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace Grimoire;

public sealed partial class TasksPage : Page
{
    public TasksPage()
    {
        this.InitializeComponent();
        RefreshLists();
    }

    private void RefreshLists()
    {
        EmptyText.Visibility = Store.Lists.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        // Re-assign so progress badges rebuild too.
        ListsControl.ItemsSource = null;
        ListsControl.ItemsSource = Store.Lists;
    }

    private void OpenList(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is TodoList list)
        {
            Frame.Navigate(typeof(ListDetailPage), list.Id);
        }
    }

    /// <summary>The × on a list card deletes the whole list — after confirmation.</summary>
    private async void DeleteList(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)sender).DataContext is TodoList list
            && await Confirm.DeleteAsync(XamlRoot,
                $"Delete \"{list.Name}\"?",
                "The list and every task in it will be removed."))
        {
            Store.Lists.Remove(list);
            Store.SaveTodos();
            RefreshLists();
        }
    }

    private void AddList(object sender, RoutedEventArgs e)
    {
        var name = NewListName.Text.Trim();
        if (name.Length == 0) return;

        Store.Lists.Add(new TodoList { Name = name });
        Store.SaveTodos();
        NewListName.Text = "";
        RefreshLists();
    }

    /// <summary>Enter in the "new list name" box adds the list.</summary>
    private void Field_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            e.Handled = true;
            AddList(sender, e);
        }
    }

    private void GoBack(object sender, RoutedEventArgs e) => Frame.GoBack();
}
