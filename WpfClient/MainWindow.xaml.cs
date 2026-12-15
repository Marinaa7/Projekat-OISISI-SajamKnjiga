// Po uzoru na vezbe 4 (WPFUvod, MainWindow.xaml.cs)
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.WpfClient.Views;

namespace BookFair.WpfClient;

public partial class MainWindow : Window
{
    private const double ScreenShare = 0.75;

    public MainWindow(PosetilacController posetilacController, AutorController autorController, KnjigaController knjigaController)
    {
        InitializeComponent();
        Width = SystemParameters.PrimaryScreenWidth * ScreenShare;
        Height = SystemParameters.PrimaryScreenHeight * ScreenShare;

        PosetiociTab.Content = new PosetiociView(posetilacController);
        AutoriTab.Content = new AutoriView(autorController);
        KnjigeTab.Content = new KnjigeView(knjigaController);
    }

    private IEntityView? ActiveView => MainTabs.SelectedContent as IEntityView;

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        ActiveView?.ShowAddDialog();
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        ActiveView?.ShowEditDialog();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        ActiveView?.DeleteSelected();
    }
}