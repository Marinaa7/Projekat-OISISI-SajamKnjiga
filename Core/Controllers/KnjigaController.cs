// Po uzoru na vezbe 7 (MVCExample, Controller/VehicleController.cs)
using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;

namespace BookFair.Core.Controllers;

public class KnjigaController
{
    private readonly KnjigaDAO _knjigaDao;
    private readonly KupovinaDAO _kupovinaDao;
    private readonly ListaZeljaDAO _listaZeljaDao;
    private readonly KnjigaAutorDAO _knjigaAutorDao;
    private readonly IzdavacDAO _izdavacDao;

    public KnjigaController(KnjigaDAO knjigaDao, KupovinaDAO kupovinaDao, ListaZeljaDAO listaZeljaDao,
                            KnjigaAutorDAO knjigaAutorDao, IzdavacDAO izdavacDao)
    {
        _knjigaDao = knjigaDao;
        _kupovinaDao = kupovinaDao;
        _listaZeljaDao = listaZeljaDao;
        _knjigaAutorDao = knjigaAutorDao;
        _izdavacDao = izdavacDao;
    }

    public List<Knjiga> GetAll() => _knjigaDao.GetAll();

    public Knjiga? GetById(int bookId) => _knjigaDao.GetById(bookId);

    public List<Izdavac> GetPublishers() => _izdavacDao.GetAll();

    public bool IsIsbnTaken(string isbn, int exceptBookId) =>
        _knjigaDao.GetAll().Exists(k => k.Isbn == isbn && k.Id != exceptBookId);

    public void Add(Knjiga knjiga) => _knjigaDao.Add(knjiga);

    public void Update(Knjiga knjiga) => _knjigaDao.Update(knjiga);

    public string? GetDeleteBlockReason(int bookId)
    {
        int purchaseCount = _kupovinaDao.GetAll().Count(k => k.BookId == bookId);
        return purchaseCount > 0
            ? $"Knjiga ima kupovina: {purchaseCount}. Ne može se obrisati dok se te kupovine ne ponište."
            : null;
    }

    public int CountWishlists(int bookId) => _listaZeljaDao.GetVisitorIds(bookId).Count;

    public void Delete(int bookId)
    {
        _listaZeljaDao.RemoveByBook(bookId);
        _knjigaAutorDao.RemoveByBook(bookId);
        _knjigaDao.Remove(bookId);
    }

    public void Subscribe(IObserver observer) => _knjigaDao.KnjigaSubject.Subscribe(observer);
}