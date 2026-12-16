// Po uzoru na vezbe 5 (CRUDExample, DTO/VehicleDTO.cs)
using System.ComponentModel;
using BookFair.Core.Models;

namespace BookFair.WpfClient.DTO;

public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
{
    private const int MaxExperience = 80;

    private static readonly string[] ValidatedProperties =
    {
        nameof(FirstName), nameof(LastName), nameof(DateOfBirth), nameof(Street), nameof(Number),
        nameof(City), nameof(Country), nameof(Phone), nameof(Email), nameof(IdCardNumber), nameof(YearsOfExperience)
    };

    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private DateTime? _dateOfBirth;
    private string _street = string.Empty;
    private string _number = string.Empty;
    private string _city = string.Empty;
    private string _country = string.Empty;
    private string _phone = string.Empty;
    private string _email = string.Empty;
    private string _idCardNumber = string.Empty;
    private string _yearsOfExperience = string.Empty;

    public int Id { get; set; }

    public int AddressId { get; set; }

    public int MinYearsOfExperience { get; set; }

    public Func<string, bool> IsIdCardNumberTaken { get; set; } = _ => false;

    public string FirstName
    {
        get => _firstName;
        set => SetField(ref _firstName, value, nameof(FirstName));
    }

    public string LastName
    {
        get => _lastName;
        set => SetField(ref _lastName, value, nameof(LastName));
    }

    public DateTime? DateOfBirth
    {
        get => _dateOfBirth;
        set => SetField(ref _dateOfBirth, value, nameof(DateOfBirth));
    }

    public string Street
    {
        get => _street;
        set => SetField(ref _street, value, nameof(Street));
    }

    public string Number
    {
        get => _number;
        set => SetField(ref _number, value, nameof(Number));
    }

    public string City
    {
        get => _city;
        set => SetField(ref _city, value, nameof(City));
    }

    public string Country
    {
        get => _country;
        set => SetField(ref _country, value, nameof(Country));
    }

    public string Phone
    {
        get => _phone;
        set => SetField(ref _phone, value, nameof(Phone));
    }

    public string Email
    {
        get => _email;
        set => SetField(ref _email, value, nameof(Email));
    }

    public string IdCardNumber
    {
        get => _idCardNumber;
        set => SetField(ref _idCardNumber, value, nameof(IdCardNumber));
    }

    public string YearsOfExperience
    {
        get => _yearsOfExperience;
        set => SetField(ref _yearsOfExperience, value, nameof(YearsOfExperience));
    }

    public bool IsValid => ValidatedProperties.All(property => Validate(property) == null);

    public string Error => string.Empty;

    public string this[string columnName] => Validate(columnName) ?? string.Empty;

    public AutorDTO()
    {
    }

    public AutorDTO(Autor autor, Adresa? adresa = null)
    {
        Id = autor.Id;
        AddressId = autor.AddressId;
        FirstName = autor.FirstName;
        LastName = autor.LastName;
        DateOfBirth = autor.DateOfBirth.ToDateTime(TimeOnly.MinValue);
        Phone = autor.Phone;
        Email = autor.Email;
        IdCardNumber = autor.IdCardNumber;
        YearsOfExperience = autor.YearsOfExperience.ToString();

        if (adresa != null)
        {
            Street = adresa.Street;
            Number = adresa.Number;
            City = adresa.City;
            Country = adresa.Country;
        }
    }

    public Autor ToAutor()
    {
        return new Autor
        {
            Id = Id,
            AddressId = AddressId,
            FirstName = FirstName.Trim(),
            LastName = LastName.Trim(),
            DateOfBirth = DateOnly.FromDateTime(DateOfBirth ?? DateTime.Today),
            Phone = Phone.Trim(),
            Email = Email.Trim(),
            IdCardNumber = IdCardNumber.Trim(),
            YearsOfExperience = FieldValidator.ParseInteger(YearsOfExperience)
        };
    }

    public Adresa ToAdresa()
    {
        return new Adresa
        {
            Id = AddressId,
            Street = Street.Trim(),
            Number = Number.Trim(),
            City = City.Trim(),
            Country = Country.Trim()
        };
    }

    private string? Validate(string propertyName)
    {
        return propertyName switch
        {
            nameof(FirstName) => FieldValidator.Required(FirstName),
            nameof(LastName) => FieldValidator.Required(LastName),
            nameof(DateOfBirth) => FieldValidator.PastDate(DateOfBirth),
            nameof(Street) => FieldValidator.Required(Street),
            nameof(Number) => FieldValidator.Required(Number),
            nameof(City) => FieldValidator.Required(City),
            nameof(Country) => FieldValidator.Required(Country),
            nameof(Phone) => FieldValidator.Phone(Phone),
            nameof(Email) => FieldValidator.Email(Email),
            nameof(IdCardNumber) => ValidateIdCardNumber(),
            nameof(YearsOfExperience) => ValidateYearsOfExperience(),
            _ => null
        };
    }

    private string? ValidateIdCardNumber()
    {
        string? error = FieldValidator.Required(IdCardNumber);
        if (error != null)
        {
            return error;
        }

        return IsIdCardNumberTaken(IdCardNumber.Trim()) ? "Ovaj broj lične karte već ima drugi autor." : null;
    }

    private string? ValidateYearsOfExperience()
    {
        string? error = FieldValidator.IntegerInRange(YearsOfExperience, 0, MaxExperience);
        if (error != null)
        {
            return error;
        }

        return FieldValidator.ParseInteger(YearsOfExperience) < MinYearsOfExperience
            ? $"Autor je šef izdavača, pa mora imati najmanje {MinYearsOfExperience} godina iskustva."
            : null;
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