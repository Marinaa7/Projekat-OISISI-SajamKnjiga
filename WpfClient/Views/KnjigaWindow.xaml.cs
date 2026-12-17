// Po uzoru na vezbe 7 (MVCExample, View/AddVehicle.xaml.cs)
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.Views;

public partial class KnjigaWindow : Window
{
    private readonly KnjigaController _knjigaController;
    private readonly bool _isNew;

    public KnjigaDTO Knjiga { get; }

    public List<IzdavacDTO> Izdavaci { get; } = new List<IzdavacDTO>();

    public KnjigaWindow(KnjigaController knjigaController, Knjiga? knjiga)
    {
        InitializeComponent();
        _knjigaController = knjigaController;
        _isNew = knjiga == null;

        foreach (Izdavac izdavac in knjigaController.GetPublishers())
        {
            Izdavaci.Add(new IzdavacDTO(izdavac, null));
        }

        Knjiga = knjiga == null ? new KnjigaDTO() : new KnjigaDTO(knjiga);
        Knjiga.IsIsbnTaken = isbn => _knjigaController.IsIsbnTaken(isbn, Knjiga.Id);

        Title = _isNew ? "Dodavanje knjige" : "Izmjena knjige";
        DataContext = this;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!Knjiga.IsValid)
        {
            return;
        }

        if (_isNew)
        {
            _knjigaController.Add(Knjiga.ToKnjiga());
        }
        else
        {
            _knjigaController.Update(Knjiga.ToKnjiga());
        }

        DialogResult = true;
    }
}