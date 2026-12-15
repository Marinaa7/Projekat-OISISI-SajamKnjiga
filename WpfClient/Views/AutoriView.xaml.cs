// Po uzoru na vezbe 7 (MVCExample, MainWindow.xaml.cs)
using System.Collections.ObjectModel;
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
    }

    public void ShowEditDialog()
    {
    }

    public void DeleteSelected()
    {
    }
}