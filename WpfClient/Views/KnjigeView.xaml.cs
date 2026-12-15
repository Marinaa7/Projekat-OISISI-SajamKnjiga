// Po uzoru na vezbe 7 (MVCExample, MainWindow.xaml.cs)
using System.Collections.ObjectModel;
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
    }

    public void ShowEditDialog()
    {
    }

    public void DeleteSelected()
    {
    }
}