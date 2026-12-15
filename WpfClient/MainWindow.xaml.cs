// Po uzoru na vezbe 4 (WPFUvod, MainWindow.xaml.cs)
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using BookFair.Core.Controllers;
using BookFair.WpfClient.Views;

namespace BookFair.WpfClient;

public partial class MainWindow : Window
{
    private const double ScreenShare = 0.75;
    private const string ClockFormat = "HH:mm dd.MM.yyyy.";

    private readonly IzdavacController _izdavacController;
    private readonly DispatcherTimer _clockTimer;

    public MainWindow(PosetilacController posetilacController, AutorController autorController, KnjigaController knjigaController,
                      IzdavacController izdavacController)
    {
        InitializeComponent();
        Width = SystemParameters.PrimaryScreenWidth * ScreenShare;
        Height = SystemParameters.PrimaryScreenHeight * ScreenShare;

        PosetiociTab.Content = new PosetiociView(posetilacController);
        AutoriTab.Content = new AutoriView(autorController);
        KnjigeTab.Content = new KnjigeView(knjigaController);
        _izdavacController = izdavacController;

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

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Sve izmjene se čuvaju u folderu Data odmah po potvrdi, pa je trenutno stanje aplikacije sačuvano.",
                        App.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void OpenPosetioci_Click(object sender, RoutedEventArgs e)
    {
        MainTabs.SelectedItem = PosetiociTab;
    }

    private void OpenKnjige_Click(object sender, RoutedEventArgs e)
    {
        MainTabs.SelectedItem = KnjigeTab;
    }

    private void OpenAutori_Click(object sender, RoutedEventArgs e)
    {
        MainTabs.SelectedItem = AutoriTab;
    }

    private void OpenIzdavaci_Click(object sender, RoutedEventArgs e)
    {
        IzdavaciWindow izdavaciWindow = new IzdavaciWindow(_izdavacController);
        izdavaciWindow.Owner = this;
        izdavaciWindow.ShowDialog();
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        AboutWindow aboutWindow = new AboutWindow();
        aboutWindow.Owner = this;
        aboutWindow.ShowDialog();
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F1)
        {
            About_Click(sender, e);
            e.Handled = true;
            return;
        }

        if (Keyboard.Modifiers != ModifierKeys.Control)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.N:
                Add_Click(sender, e);
                break;
            case Key.E:
                Edit_Click(sender, e);
                break;
            case Key.D:
                Delete_Click(sender, e);
                break;
            case Key.S:
                Save_Click(sender, e);
                break;
            case Key.D1:
                OpenPosetioci_Click(sender, e);
                break;
            case Key.D2:
                OpenKnjige_Click(sender, e);
                break;
            case Key.D3:
                OpenAutori_Click(sender, e);
                break;
            case Key.D4:
                OpenIzdavaci_Click(sender, e);
                break;
            case Key.Q:
                Close_Click(sender, e);
                break;
            default:
                return;
        }

        e.Handled = true;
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