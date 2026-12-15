// Po uzoru na vezbe 7 (MVCExample, MainWindow.xaml.cs)
using System.Collections.ObjectModel;
using System.Windows;
using BookFair.Core.Controllers;
using BookFair.Core.Models;
using BookFair.WpfClient.DTO;

namespace BookFair.WpfClient.Views;

public partial class IzdavaciWindow : Window
{
    public ObservableCollection<IzdavacDTO> Izdavaci { get; } = new ObservableCollection<IzdavacDTO>();

    public IzdavaciWindow(IzdavacController izdavacController)
    {
        InitializeComponent();
        DataContext = this;

        foreach (Izdavac izdavac in izdavacController.GetAll())
        {
            Izdavaci.Add(new IzdavacDTO(izdavac, izdavacController.GetHeadAuthor(izdavac.HeadAuthorId)));
        }
    }
}