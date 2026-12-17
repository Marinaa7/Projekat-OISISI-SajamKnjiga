// Po uzoru na vezbe 5 (CRUDExample, DTO/VehicleDTO.cs)
using System.ComponentModel;
using System.Globalization;
using BookFair.Core.Models;

namespace BookFair.WpfClient.DTO;

public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
{
    private const string AllowedIsbnCharacters = "0123456789-Xx";
    private const double MinPrice = 0.01;
    private const double MaxPrice = 1000000;
    private const int MaxPageCount = 100000;

    private static readonly string[] ValidatedProperties =
    {
        nameof(Isbn), nameof(Title), nameof(Genre), nameof(PublicationYearText), nameof(PriceText),
        nameof(PageCountText), nameof(PublisherId)
    };

    private string _isbn = string.Empty;
    private string _title = string.Empty;
    private string _genre = string.Empty;
    private string _publicationYearText = string.Empty;
    private string _priceText = string.Empty;
    private string _pageCountText = string.Empty;
    private int _publisherId;

    public int Id { get; set; }

    public Func<string, bool> IsIsbnTaken { get; set; } = _ => false;

    public string Isbn
    {
        get => _isbn;
        set => SetField(ref _isbn, value, nameof(Isbn));
    }

    public string Title
    {
        get => _title;
        set => SetField(ref _title, value, nameof(Title));
    }

    public string Genre
    {
        get => _genre;
        set => SetField(ref _genre, value, nameof(Genre));
    }

    public string PublicationYearText
    {
        get => _publicationYearText;
        set
        {
            SetField(ref _publicationYearText, value, nameof(PublicationYearText));
            OnPropertyChanged(nameof(PublicationYear));
        }
    }

    public string PriceText
    {
        get => _priceText;
        set
        {
            SetField(ref _priceText, value, nameof(PriceText));
            OnPropertyChanged(nameof(Price));
        }
    }

    public string PageCountText
    {
        get => _pageCountText;
        set => SetField(ref _pageCountText, value, nameof(PageCountText));
    }

    public int PublisherId
    {
        get => _publisherId;
        set => SetField(ref _publisherId, value, nameof(PublisherId));
    }

    public int PublicationYear => FieldValidator.IntegerInRange(PublicationYearText, 1, DateTime.Today.Year) == null
        ? FieldValidator.ParseInteger(PublicationYearText)
        : 0;

    public double Price => FieldValidator.DecimalInRange(PriceText, MinPrice, MaxPrice) == null
        ? FieldValidator.ParseDecimal(PriceText)
        : 0;

    public bool IsValid => ValidatedProperties.All(property => Validate(property) == null);

    public string Error => string.Empty;

    public string this[string columnName] => Validate(columnName) ?? string.Empty;

    public KnjigaDTO()
    {
    }

    public KnjigaDTO(Knjiga knjiga)
    {
        Id = knjiga.Id;
        Isbn = knjiga.Isbn;
        Title = knjiga.Title;
        Genre = knjiga.Genre;
        PublicationYearText = knjiga.PublicationYear.ToString(CultureInfo.InvariantCulture);
        PriceText = knjiga.Price.ToString("0.00", CultureInfo.InvariantCulture);
        PageCountText = knjiga.PageCount.ToString(CultureInfo.InvariantCulture);
        PublisherId = knjiga.PublisherId;
    }

    public Knjiga ToKnjiga()
    {
        return new Knjiga
        {
            Id = Id,
            Isbn = Isbn.Trim(),
            Title = Title.Trim(),
            Genre = Genre.Trim(),
            PublicationYear = FieldValidator.ParseInteger(PublicationYearText),
            Price = FieldValidator.ParseDecimal(PriceText),
            PageCount = FieldValidator.ParseInteger(PageCountText),
            PublisherId = PublisherId
        };
    }

    private string? Validate(string propertyName)
    {
        return propertyName switch
        {
            nameof(Isbn) => ValidateIsbn(),
            nameof(Title) => FieldValidator.Required(Title),
            nameof(Genre) => FieldValidator.Required(Genre),
            nameof(PublicationYearText) => FieldValidator.IntegerInRange(PublicationYearText, 1, DateTime.Today.Year),
            nameof(PriceText) => FieldValidator.DecimalInRange(PriceText, MinPrice, MaxPrice),
            nameof(PageCountText) => FieldValidator.IntegerInRange(PageCountText, 1, MaxPageCount),
            nameof(PublisherId) => PublisherId > 0 ? null : "Izaberite izdavača.",
            _ => null
        };
    }

    private string? ValidateIsbn()
    {
        string? error = FieldValidator.Required(Isbn);
        if (error != null)
        {
            return error;
        }

        string isbn = Isbn.Trim();
        if (!isbn.All(c => AllowedIsbnCharacters.Contains(c)) || !isbn.Any(char.IsDigit))
        {
            return "ISBN može sadržati samo cifre, crtice i slovo X.";
        }

        return IsIsbnTaken(isbn) ? "Knjiga sa ovim ISBN-om već postoji." : null;
    }

    private void SetField<T>(ref T field, T value, string propertyName)
    {
        if (!EqualityComparer<T>.Default.Equals(field, value))
        {
            field = value;
            OnPropertyChanged(propertyName);
            OnPropertyChanged(nameof(IsValid));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}