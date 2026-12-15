// Po uzoru na vezbe 7 (MVCExample, Controller/VehicleController.cs)
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;

namespace BookFair.Core.Controllers;

public class AutorController
{
    public const int MinHeadExperience = 5;

    private readonly AutorDAO _autorDao;
    private readonly AdresaDAO _adresaDao;
    private readonly PosetilacDAO _posetilacDao;
    private readonly IzdavacDAO _izdavacDao;
    private readonly KnjigaAutorDAO _knjigaAutorDao;

    public AutorController(AutorDAO autorDao, AdresaDAO adresaDao, PosetilacDAO posetilacDao,
                           IzdavacDAO izdavacDao, KnjigaAutorDAO knjigaAutorDao)
    {
        _autorDao = autorDao;
        _adresaDao = adresaDao;
        _posetilacDao = posetilacDao;
        _izdavacDao = izdavacDao;
        _knjigaAutorDao = knjigaAutorDao;
    }

    public List<Autor> GetAll() => _autorDao.GetAll();

    public Adresa? GetAddress(int addressId) => _adresaDao.GetById(addressId);

    public bool IsIdCardNumberTaken(string idCardNumber, int exceptAuthorId) =>
        _autorDao.GetAll().Any(a => a.IdCardNumber == idCardNumber && a.Id != exceptAuthorId);

    public List<Izdavac> PublishersHeadedBy(int authorId) =>
        _izdavacDao.GetAll().Where(i => i.HeadAuthorId == authorId).ToList();

    public Autor Add(Autor autor, Adresa adresa)
    {
        _adresaDao.Add(adresa);
        autor.AddressId = adresa.Id;
        return _autorDao.Add(autor);
    }

    public void Update(Autor autor, Adresa adresa)
    {
        Adresa? existing = _adresaDao.GetById(autor.AddressId);

        if (existing is null || (IsAddressShared(existing.Id, autor.Id) && !IsSameAddress(existing, adresa)))
        {
            _adresaDao.Add(adresa);
            autor.AddressId = adresa.Id;
        }
        else
        {
            adresa.Id = existing.Id;
            _adresaDao.Update(adresa);
        }

        _autorDao.Update(autor);
    }

    public string? GetDeleteBlockReason(int authorId)
    {
        List<Izdavac> headOf = PublishersHeadedBy(authorId);
        if (headOf.Count > 0)
        {
            return $"Autor je šef izdavača ({string.Join(", ", headOf.Select(i => i.Name))}). Prvo postavite drugog šefa izdavača.";
        }

        int bookCount = _knjigaAutorDao.GetBookIds(authorId).Count;
        if (bookCount > 0)
        {
            return $"Autor ima knjiga: {bookCount}. Prvo ga uklonite sa tih knjiga ili obrišite knjige.";
        }

        return null;
    }

    public void Delete(int authorId) => _autorDao.Remove(authorId);

    public void Subscribe(IObserver observer) => _autorDao.AutorSubject.Subscribe(observer);

    private bool IsAddressShared(int addressId, int authorId) =>
        _posetilacDao.GetAll().Any(p => p.AddressId == addressId) ||
        _autorDao.GetAll().Any(a => a.AddressId == addressId && a.Id != authorId);

    private static bool IsSameAddress(Adresa first, Adresa second) =>
        first.Street == second.Street && first.Number == second.Number &&
        first.City == second.City && first.Country == second.Country;
}