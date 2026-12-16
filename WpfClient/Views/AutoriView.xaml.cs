// Po uzoru na vezbe 7 (MVCExample, MainWindow.xaml.cs)
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.Views;

public partial class AutoriView : UserControl, IObserver, IEntityView
{
    private readonly AutorController _autorController;

    public ObservableCollection<AutorDTO> Autori { get; } = new ObservableCollection<AutorDTO>();

    public AutorDTO? SelectedAutor { get; set; }

    public AutoriView(AutorController autorController)
    {
        InitializeComponent();
        DataContext = this;
        _autorController = autorController;
        _autorController.Subscribe(this);
        Update();
    }

    public void Update()
    {
        Autori.Clear();
        foreach (Autor autor in _autorController.GetAll())
        {
            Autori.Add(new AutorDTO(autor));
        }
    }

    public void ShowAddDialog()
    {
        AutorWindow autorWindow = new AutorWindow(_autorController, null);
        autorWindow.Owner = Window.GetWindow(this);
        autorWindow.ShowDialog();
    }

    public void ShowEditDialog()
    {
        Autor? autor = FindSelectedAutor();
        if (autor == null)
        {
            return;
        }

        AutorWindow autorWindow = new AutorWindow(_autorController, autor);
        autorWindow.Owner = Window.GetWindow(this);
        autorWindow.ShowDialog();
    }

    public void DeleteSelected()
    {
        Autor? autor = FindSelectedAutor();
        if (autor == null)
        {
            return;
        }

        string? blockReason = _autorController.GetDeleteBlockReason(autor.Id);
        if (blockReason != null)
        {
            MessageBox.Show(blockReason, "Brisanje autora", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (ConfirmWindow.Ask(Window.GetWindow(this), "Brisanje autora",
                              $"Da li ste sigurni da želite da obrišete autora {autor.FirstName} {autor.LastName}?"))
        {
            _autorController.Delete(autor.Id);
        }
    }

    private Autor? FindSelectedAutor()
    {
        if (SelectedAutor == null)
        {
            MessageBox.Show("Prvo izaberite autora u tabeli.", App.AppName, MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }

        return _autorController.GetAll().Find(a => a.Id == SelectedAutor.Id);
    }
}