// Po uzoru na vezbe 7 (MVCExample, MainWindow.xaml.cs)
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.Views;

public partial class PosetiociView : UserControl, IObserver, IEntityView
{
    private readonly PosetilacController _posetilacController;

    public ObservableCollection<PosetilacDTO> Posetioci { get; } = new ObservableCollection<PosetilacDTO>();

    public PosetilacDTO? SelectedPosetilac { get; set; }

    public PosetiociView(PosetilacController posetilacController)
    {
        InitializeComponent();
        DataContext = this;
        _posetilacController = posetilacController;
        _posetilacController.Subscribe(this);
        Update();
    }

    public void Update()
    {
        Posetioci.Clear();
        foreach (Posetilac posetilac in _posetilacController.GetAll())
        {
            Posetioci.Add(new PosetilacDTO(posetilac, _posetilacController.GetAddress(posetilac.AddressId)));
        }
    }

    public void ShowAddDialog()
    {
        PosetilacWindow posetilacWindow = new PosetilacWindow(_posetilacController, null);
        posetilacWindow.Owner = Window.GetWindow(this);
        posetilacWindow.ShowDialog();
    }

    public void ShowEditDialog()
    {
        Posetilac? posetilac = FindSelectedPosetilac();
        if (posetilac == null)
        {
            return;
        }

        PosetilacWindow posetilacWindow = new PosetilacWindow(_posetilacController, posetilac);
        posetilacWindow.Owner = Window.GetWindow(this);
        posetilacWindow.ShowDialog();
    }

    public void DeleteSelected()
    {
        Posetilac? posetilac = FindSelectedPosetilac();
        if (posetilac == null)
        {
            return;
        }

        int purchaseCount = _posetilacController.CountPurchases(posetilac.Id);
        int wishlistCount = _posetilacController.CountWishlist(posetilac.Id);
        string fullName = $"{posetilac.FirstName} {posetilac.LastName}";
        string question = purchaseCount == 0 && wishlistCount == 0
            ? $"Da li ste sigurni da želite da obrišete posjetioca {fullName}?"
            : $"Posjetilac {fullName} ima kupovina: {purchaseCount} i knjiga na listi želja: {wishlistCount}. " +
              "Kupovine i lista želja biće obrisane zajedno sa posjetiocem. Da li ste sigurni da želite da ga obrišete?";

        if (ConfirmWindow.Ask(Window.GetWindow(this), "Brisanje posjetioca", question))
        {
            _posetilacController.Delete(posetilac.Id);
        }
    }

    private Posetilac? FindSelectedPosetilac()
    {
        if (SelectedPosetilac == null)
        {
            MessageBox.Show("Prvo izaberite posjetioca u tabeli.", App.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }

        return _posetilacController.GetById(SelectedPosetilac.Id);
    }
}