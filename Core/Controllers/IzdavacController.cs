// Po uzoru na vezbe 7 (MVCExample, Controller/VehicleController.cs)
using BookFair.Core.DAO;
using BookFair.Core.Models;

namespace BookFair.Core.Controllers;

public class IzdavacController
{
    private readonly IzdavacDAO _izdavacDao;
    private readonly AutorDAO _autorDao;

    public IzdavacController(IzdavacDAO izdavacDao, AutorDAO autorDao)
    {
        _izdavacDao = izdavacDao;
        _autorDao = autorDao;
    }

    public List<Izdavac> GetAll()
    {
        return _izdavacDao.GetAll();
    }

    public Autor? GetHeadAuthor(int authorId)
    {
        return _autorDao.GetById(authorId);
    }
}