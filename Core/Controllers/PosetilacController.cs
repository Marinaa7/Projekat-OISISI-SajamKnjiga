// Po uzoru na vezbe 7 (MVCExample, Controller/VehicleController.cs)
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;

namespace BookFair.Core.Controllers;

public class PosetilacController
{
    private readonly PosetilacDAO _posetilacDao;
    private readonly AdresaDAO _adresaDao;

    public PosetilacController(PosetilacDAO posetilacDao, AdresaDAO adresaDao)
    {
        _posetilacDao = posetilacDao;
        _adresaDao = adresaDao;
    }

    public List<Posetilac> GetAll()
    {
        return _posetilacDao.GetAll();
    }

    public Adresa? GetAddress(int addressId)
    {
        return _adresaDao.GetById(addressId);
    }

    public void Subscribe(IObserver observer)
    {
        _posetilacDao.PosetilacSubject.Subscribe(observer);
    }
}