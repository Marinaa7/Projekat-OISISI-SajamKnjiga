// Po uzoru na vezbe 4 (WPFUvod, MainWindow.xaml.cs)
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using BookFair.Core.Controllers;
using BookFair.WpfClient.Views;

namespace BookFair.WpfClient;

public partial class MainWindow : Window
{
    private const double ScreenShare = 0.75;
    private const string ClockFormat = "HH:mm dd.MM.yyyy.";

    private readonly DispatcherTimer _clockTimer;

    public MainWindow(PosetilacController posetilacController, AutorController autorController, KnjigaController knjigaController)
    {
        InitializeComponent();
        Width = SystemParameters.PrimaryScreenWidth * ScreenShare;
        Height = SystemParameters.PrimaryScreenHeight * ScreenShare;

        PosetiociTab.Content = new PosetiociView(posetilacController);
        AutoriTab.Content = new AutoriView(autorController);
        KnjigeTab.Content = new KnjigeView(knjigaController);

        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += ClockTimer_Tick;
        _clockTimer.Start();

        UpdateClock();
        UpdateTabName();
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

    private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.OriginalSource == MainTabs)
        {
            UpdateTabName();
        }
    }

    private void ClockTimer_Tick(object? sender, EventArgs e)
    {
        UpdateClock();
    }

    private void UpdateClock()
    {
        ClockText.Text = DateTime.Now.ToString(ClockFormat);
    }

    private void UpdateTabName()
    {
        string tabName = MainTabs.SelectedItem is TabItem tab ? tab.Header.ToString() ?? string.Empty : string.Empty;
        AppAndTabText.Text = $"{App.AppName} - {tabName}";
    }
}