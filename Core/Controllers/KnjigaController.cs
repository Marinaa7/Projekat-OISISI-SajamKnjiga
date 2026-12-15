// Po uzoru na vezbe 7 (MVCExample, Controller/VehicleController.cs)
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;

namespace BookFair.Core.Controllers;

public class KnjigaController
{
    private readonly KnjigaDAO _knjigaDao;

    public KnjigaController(KnjigaDAO knjigaDao)
    {
        _knjigaDao = knjigaDao;
    }

    public List<Knjiga> GetAll() => _knjigaDao.GetAll();

    public void Subscribe(IObserver observer) => _knjigaDao.KnjigaSubject.Subscribe(observer);
}