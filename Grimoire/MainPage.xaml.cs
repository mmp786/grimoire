namespace Grimoire;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        this.InitializeComponent();
    }

    private void OpenTasks(object sender, RoutedEventArgs e)
        => Frame.Navigate(typeof(TasksPage));

    private void OpenLedger(object sender, RoutedEventArgs e)
        => Frame.Navigate(typeof(LedgerPage));
}
