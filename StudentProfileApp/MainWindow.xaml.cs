using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace StudentProfileApp;

public partial class MainWindow : Window
{
    private const string ValidUsername = "student";
    private const string ValidPassword = "wpf2026";

    public MainWindow()
    {
        InitializeComponent();
        btnLogin.IsEnabled = false;
    }

    private void UpdateLoginButtonState()
    {
        if (btnLogin == null || txtUsername == null || pwdPassword == null)
            return;

        btnLogin.IsEnabled = !string.IsNullOrEmpty(txtUsername.Text)
                          && !string.IsNullOrEmpty(pwdPassword.Password);
    }

    private void txtUsername_TextChanged(object sender, TextChangedEventArgs e)
    {
        UpdateLoginButtonState();
    }

    private void pwdPassword_PasswordChanged(object sender, RoutedEventArgs e)
    {
        UpdateLoginButtonState();
    }

    private void btnLogin_Click(object sender, RoutedEventArgs e)
    {
        if (txtUsername.Text == ValidUsername && pwdPassword.Password == ValidPassword)
        {
            new ProfileWindow(txtUsername.Text).Show();
            Close();
        }
        else
        {
            tbLoginStatus.Text = "Invalid username or password.";
            tbLoginStatus.Foreground = Brushes.Red;
            pwdPassword.Clear();
            pwdPassword.Focus();
        }
    }
}