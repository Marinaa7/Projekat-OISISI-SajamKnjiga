// Po uzoru na vezbe 7 (MVCExample, View/AddVehicle.xaml.cs)
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.Views;

public partial class AutorWindow : Window
{
    private readonly AutorController _autorController;
    private readonly bool _isNew;

    public AutorDTO Autor { get; }

    public AutorWindow(AutorController autorController, Autor? autor)
    {
        InitializeComponent();
        _autorController = autorController;
        _isNew = autor == null;

        Autor = autor == null ? new AutorDTO() : new AutorDTO(autor, autorController.GetAddress(autor.AddressId));
        Autor.IsIdCardNumberTaken = idCardNumber => _autorController.IsIdCardNumberTaken(idCardNumber, Autor.Id);
        if (!_isNew && _autorController.PublishersHeadedBy(Autor.Id).Count > 0)
        {
            Autor.MinYearsOfExperience = AutorController.MinHeadExperience;
        }

        Title = _isNew ? "Dodavanje autora" : "Izmjena autora";
        DataContext = this;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!Autor.IsValid)
        {
            return;
        }

        if (_isNew)
        {
            _autorController.Add(Autor.ToAutor(), Autor.ToAdresa());
        }
        else
        {
            _autorController.Update(Autor.ToAutor(), Autor.ToAdresa());
        }

        DialogResult = true;
    }
}