// Po uzoru na vezbe 7 (MVCExample, Controller/VehicleController.cs)
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;

namespace BookFair.Core.Controllers;

public class AutorController
{
    private readonly AutorDAO _autorDao;

    public AutorController(AutorDAO autorDao)
    {
        _autorDao = autorDao;
    }

    public List<Autor> GetAll() => _autorDao.GetAll();

    public void Subscribe(IObserver observer) => _autorDao.AutorSubject.Subscribe(observer);
}