using System;
using System.Windows;

namespace StudentProfileApp;

public partial class ProfileWindow : Window
{
    private readonly string _username;

    public ProfileWindow(string username)
    {
        InitializeComponent();
        _username = username;
    }

    private void ProfileWindow_Loaded(object sender, RoutedEventArgs e)
    {
        tbWelcome.Text = $"Welcome, {_username}!";
        tbStatus.Text = $"Logged in at {DateTime.Now:h:mm:ss tt}";
    }

    private void btnLogout_Click(object sender, RoutedEventArgs e)
    {
        MessageBoxResult result = MessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm Logout",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            new MainWindow().Show();
            Close();
        }
        else
        {
            tbStatus.Text = "Logout cancelled";
        }
    }
}