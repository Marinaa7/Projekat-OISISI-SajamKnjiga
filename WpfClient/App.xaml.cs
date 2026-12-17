using System.Windows;
using System.Windows.Threading;
using BookFair.Core.Controllers;
using BookFair.Core.DAO;

namespace BookFair.WpfClient;

public partial class App : Application
{
    public const string AppName = "Sajam knjiga";

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnDispatcherUnhandledException;

        MainWindow mainWindow;
        try
        {
            PosetilacDAO posetilacDao = new PosetilacDAO();
            AdresaDAO adresaDao = new AdresaDAO();
            AutorDAO autorDao = new AutorDAO();
            KnjigaDAO knjigaDao = new KnjigaDAO();
            IzdavacDAO izdavacDao = new IzdavacDAO();
            KnjigaAutorDAO knjigaAutorDao = new KnjigaAutorDAO();
            KupovinaDAO kupovinaDao = new KupovinaDAO();
            ListaZeljaDAO listaZeljaDao = new ListaZeljaDAO();

            mainWindow = new MainWindow(
                new PosetilacController(posetilacDao, adresaDao, autorDao, kupovinaDao, listaZeljaDao),
                new AutorController(autorDao, adresaDao, posetilacDao, izdavacDao, knjigaAutorDao),
                new KnjigaController(knjigaDao, kupovinaDao, listaZeljaDao, knjigaAutorDao, izdavacDao),
                new IzdavacController(izdavacDao, autorDao));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Podaci nisu mogli biti učitani: " + ex.Message + Environment.NewLine +
                            "Provjerite fajlove u folderu Data i pokrenite aplikaciju ponovo.",
                            AppName, MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
            return;
        }

        mainWindow.Show();
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show("Operacija nije izvršena: " + e.Exception.Message,
                        AppName, MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}