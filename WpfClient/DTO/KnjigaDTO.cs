// Po uzoru na vezbe 5 (CRUDExample, DTO/VehicleDTO.cs)
using System.ComponentModel;
using BookFair.Core.Models;

namespace BookFair.WpfClient.DTO;

public class KnjigaDTO : INotifyPropertyChanged
{
    private string _isbn = string.Empty;
    private string _title = string.Empty;
    private double _price;
    private int _publicationYear;
    private string _genre = string.Empty;

    public int Id { get; set; }

    public string Isbn
    {
        get => _isbn;
        set
        {
            if (value != _isbn)
            {
                _isbn = value;
                OnPropertyChanged(nameof(Isbn));
            }
        }
    }

    public string Title
    {
        get => _title;
        set
        {
            if (value != _title)
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }
    }

    public double Price
    {
        get => _price;
        set
        {
            if (value != _price)
            {
                _price = value;
                OnPropertyChanged(nameof(Price));
            }
        }
    }

    public int PublicationYear
    {
        get => _publicationYear;
        set
        {
            if (value != _publicationYear)
            {
                _publicationYear = value;
                OnPropertyChanged(nameof(PublicationYear));
            }
        }
    }

    public string Genre
    {
        get => _genre;
        set
        {
            if (value != _genre)
            {
                _genre = value;
                OnPropertyChanged(nameof(Genre));
            }
        }
    }

    public KnjigaDTO()
    {
    }

    public KnjigaDTO(Knjiga knjiga)
    {
        Id = knjiga.Id;
        Isbn = knjiga.Isbn;
        Title = knjiga.Title;
        Price = knjiga.Price;
        PublicationYear = knjiga.PublicationYear;
        Genre = knjiga.Genre;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}