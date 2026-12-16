using System.Windows;

namespace BookFair.WpfClient.Views;

public partial class ConfirmWindow : Window
{
    public ConfirmWindow(string title, string message)
    {
        InitializeComponent();
        Title = title;
        MessageText.Text = message;
    }

    public static bool Ask(Window? owner, string title, string message)
    {
        ConfirmWindow confirmWindow = new ConfirmWindow(title, message);
        confirmWindow.Owner = owner;
        return confirmWindow.ShowDialog() == true;
    }

    private void Yes_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }
}