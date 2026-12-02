using Grimoire.Services;
using Microsoft.UI.Xaml.Input;
using Windows.System;

namespace Grimoire;

public sealed partial class LoginPage : Page
{
    public LoginPage()
    {
        this.InitializeComponent();
    }

    private async void SignIn(object sender, RoutedEventArgs e)
    {
        var email = EmailBox.Text.Trim();
        var password = PasswordBox.Password;

        if (email.Length == 0 || password.Length == 0)
        {
            ShowError("Enter your email and password.");
            return;
        }

        SignInButton.IsEnabled = false;
        ErrorText.Visibility = Visibility.Collapsed;

        var result = await FirebaseAuth.SignInAsync(email, password, RememberBox.IsChecked == true);

        if (result.Ok)
        {
            Frame.Navigate(typeof(MainPage));
        }
        else
        {
            ShowError(result.Error);
            SignInButton.IsEnabled = true;
        }
    }

    private void SignInKeys(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            e.Handled = true;
            SignIn(sender, e);
        }
    }

    private void ShowError(string message)
    {
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
    }
}
