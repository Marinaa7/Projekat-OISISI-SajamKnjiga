// Po uzoru na vezbe 7 (MVCExample, Controller/VehicleController.cs)
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;

namespace BookFair.Core.Controllers;

public class PosetilacController
{
    private readonly PosetilacDAO _posetilacDao;
    private readonly AdresaDAO _adresaDao;
    private readonly AutorDAO _autorDao;
    private readonly KupovinaDAO _kupovinaDao;
    private readonly ListaZeljaDAO _listaZeljaDao;

    public PosetilacController(PosetilacDAO posetilacDao, AdresaDAO adresaDao, AutorDAO autorDao,
                               KupovinaDAO kupovinaDao, ListaZeljaDAO listaZeljaDao)
    {
        _posetilacDao = posetilacDao;
        _adresaDao = adresaDao;
        _autorDao = autorDao;
        _kupovinaDao = kupovinaDao;
        _listaZeljaDao = listaZeljaDao;
    }

    public List<Posetilac> GetAll()
    {
        return _posetilacDao.GetAll();
    }

    public Posetilac? GetById(int visitorId)
    {
        return _posetilacDao.GetById(visitorId);
    }

    public Adresa? GetAddress(int addressId)
    {
        return _adresaDao.GetById(addressId);
    }

    public bool IsCardNumberTaken(string cardNumber, int exceptVisitorId)
    {
        return _posetilacDao.GetAll().Exists(p => p.CardNumber == cardNumber && p.Id != exceptVisitorId);
    }

    public void Add(Posetilac posetilac, Adresa adresa)
    {
        _adresaDao.Add(adresa);
        posetilac.AddressId = adresa.Id;
        _posetilacDao.Add(posetilac);
    }

    public void Update(Posetilac posetilac, Adresa adresa)
    {
        Adresa? existing = _adresaDao.GetById(posetilac.AddressId);

        if (existing == null || (IsAddressShared(existing.Id, posetilac.Id) && !IsSameAddress(existing, adresa)))
        {
            _adresaDao.Add(adresa);
            posetilac.AddressId = adresa.Id;
        }
        else
        {
            adresa.Id = existing.Id;
            _adresaDao.Update(adresa);
        }

        _posetilacDao.Update(posetilac);
    }

    public int CountPurchases(int visitorId)
    {
        return _kupovinaDao.GetAll().Count(k => k.VisitorId == visitorId);
    }

    public int CountWishlist(int visitorId)
    {
        return _listaZeljaDao.GetBookIds(visitorId).Count;
    }

    public void Delete(int visitorId)
    {
        List<Kupovina> kupovine = _kupovinaDao.GetAll().Where(k => k.VisitorId == visitorId).ToList();
        foreach (Kupovina kupovina in kupovine)
        {
            _kupovinaDao.Remove(kupovina.Id);
        }

        _listaZeljaDao.RemoveByVisitor(visitorId);
        _posetilacDao.Remove(visitorId);
    }

    public void Subscribe(IObserver observer)
    {
        _posetilacDao.PosetilacSubject.Subscribe(observer);
    }

    private bool IsAddressShared(int addressId, int visitorId)
    {
        return _posetilacDao.GetAll().Exists(p => p.AddressId == addressId && p.Id != visitorId)
               || _autorDao.GetAll().Exists(a => a.AddressId == addressId);
    }

    private static bool IsSameAddress(Adresa first, Adresa second)
    {
        return first.Street == second.Street && first.Number == second.Number
               && first.City == second.City && first.Country == second.Country;
    }
}