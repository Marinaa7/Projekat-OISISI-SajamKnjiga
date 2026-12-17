// Po uzoru na vezbe 7 (MVCExample, MainWindow.xaml.cs)
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.Views;

public partial class KnjigeView : UserControl, IObserver, IEntityView
{
    private readonly KnjigaController _knjigaController;

    public ObservableCollection<KnjigaDTO> Knjige { get; } = new ObservableCollection<KnjigaDTO>();

    public KnjigaDTO? SelectedKnjiga { get; set; }

    public KnjigeView(KnjigaController knjigaController)
    {
        InitializeComponent();
        DataContext = this;
        _knjigaController = knjigaController;
        _knjigaController.Subscribe(this);
        Update();
    }

    public void Update()
    {
        Knjige.Clear();
        foreach (Knjiga knjiga in _knjigaController.GetAll())
        {
            Knjige.Add(new KnjigaDTO(knjiga));
        }
    }

    public void ShowAddDialog()
    {
        if (_knjigaController.GetPublishers().Count == 0)
        {
            MessageBox.Show("U sistemu nema izdavača, pa nije moguće dodati knjigu.", App.AppName,
                            MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        KnjigaWindow knjigaWindow = new KnjigaWindow(_knjigaController, null);
        knjigaWindow.Owner = Window.GetWindow(this);
        knjigaWindow.ShowDialog();
    }

    public void ShowEditDialog()
    {
        Knjiga? knjiga = FindSelectedKnjiga();
        if (knjiga == null)
        {
            return;
        }

        KnjigaWindow knjigaWindow = new KnjigaWindow(_knjigaController, knjiga);
        knjigaWindow.Owner = Window.GetWindow(this);
        knjigaWindow.ShowDialog();
    }

    public void DeleteSelected()
    {
        Knjiga? knjiga = FindSelectedKnjiga();
        if (knjiga == null)
        {
            return;
        }

        string? blockReason = _knjigaController.GetDeleteBlockReason(knjiga.Id);
        if (blockReason != null)
        {
            MessageBox.Show(blockReason, "Brisanje knjige", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        int wishlistCount = _knjigaController.CountWishlists(knjiga.Id);
        string question = wishlistCount == 0
            ? $"Da li ste sigurni da želite da obrišete knjigu '{knjiga.Title}'?"
            : $"Knjiga '{knjiga.Title}' je na listi želja kod posjetilaca: {wishlistCount} i biće uklonjena sa tih lista. Da li ste sigurni da želite da je obrišete?";

        if (ConfirmWindow.Ask(Window.GetWindow(this), "Brisanje knjige", question))
        {
            _knjigaController.Delete(knjiga.Id);
        }
    }

    private Knjiga? FindSelectedKnjiga()
    {
        if (SelectedKnjiga == null)
        {
            MessageBox.Show("Prvo izaberite knjigu u tabeli.", App.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }

        return _knjigaController.GetById(SelectedKnjiga.Id);
    }
}