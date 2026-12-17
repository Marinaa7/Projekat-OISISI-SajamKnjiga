// Po uzoru na vezbe 7 (MVCExample, View/AddVehicle.xaml.cs)
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.Views;

public partial class PosetilacWindow : Window
{
    private readonly PosetilacController _posetilacController;
    private readonly bool _isNew;

    public PosetilacDTO Posetilac { get; }

    public PosetilacWindow(PosetilacController posetilacController, Posetilac? posetilac)
    {
        InitializeComponent();
        _posetilacController = posetilacController;
        _isNew = posetilac == null;

        Posetilac = posetilac == null
            ? new PosetilacDTO()
            : new PosetilacDTO(posetilac, posetilacController.GetAddress(posetilac.AddressId));
        Posetilac.IsCardNumberTaken = cardNumber => _posetilacController.IsCardNumberTaken(cardNumber, Posetilac.Id);

        if (_isNew)
        {
            InformacijeTab.Content = null;
            Content = InformacijeForm;
        }

        Title = _isNew ? "Dodavanje posjetioca" : "Izmjena posjetioca";
        DataContext = this;
    }

    private void Window_ContentRendered(object? sender, EventArgs e)
    {
        SizeToContent = SizeToContent.Manual;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!Posetilac.IsValid)
        {
            return;
        }

        if (_isNew)
        {
            _posetilacController.Add(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
        }
        else
        {
            _posetilacController.Update(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
        }

        DialogResult = true;
    }
}