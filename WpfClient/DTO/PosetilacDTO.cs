// Po uzoru na vezbe 5 (CRUDExample, DTO/VehicleDTO.cs)
using System.ComponentModel;
using BookFair.Core.Models;

namespace BookFair.WpfClient.DTO;

public class PosetilacDTO : INotifyPropertyChanged, IDataErrorInfo
{
    private const int MaxMembershipYear = 100;

    private static readonly string[] ValidatedProperties =
    {
        nameof(CardNumber), nameof(FirstName), nameof(LastName), nameof(DateOfBirth), nameof(Street), nameof(Number),
        nameof(City), nameof(Country), nameof(Phone), nameof(Email), nameof(MembershipYear)
    };

    private string _cardNumber = string.Empty;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private DateTime? _dateOfBirth;
    private string _street = string.Empty;
    private string _number = string.Empty;
    private string _city = string.Empty;
    private string _country = string.Empty;
    private string _phone = string.Empty;
    private string _email = string.Empty;
    private string _membershipYear = string.Empty;
    private MembershipStatus _status = MembershipStatus.R;

    public int Id { get; set; }

    public int AddressId { get; set; }

    public double AverageRating { get; set; }

    public Func<string, bool> IsCardNumberTaken { get; set; } = _ => false;

    public string CardNumber
    {
        get => _cardNumber;
        set => SetField(ref _cardNumber, value, nameof(CardNumber));
    }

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

    public string MembershipYear
    {
        get => _membershipYear;
        set => SetField(ref _membershipYear, value, nameof(MembershipYear));
    }

    public MembershipStatus Status
    {
        get => _status;
        set
        {
            SetField(ref _status, value, nameof(Status));
            OnPropertyChanged(nameof(StatusIndex));
            OnPropertyChanged(nameof(StatusText));
        }
    }

    public int StatusIndex
    {
        get => Status == MembershipStatus.V ? 1 : 0;
        set => Status = value == 1 ? MembershipStatus.V : MembershipStatus.R;
    }

    public string StatusText => Status == MembershipStatus.V ? "VIP" : "Redovan";

    public string Address => string.IsNullOrWhiteSpace(Street) ? "-" : $"{Street} {Number}, {City}, {Country}";

    public bool IsValid => ValidatedProperties.All(property => Validate(property) == null);

    public string Error => string.Empty;

    public string this[string columnName] => Validate(columnName) ?? string.Empty;

    public PosetilacDTO()
    {
    }

    public PosetilacDTO(Posetilac posetilac, Adresa? adresa)
    {
        Id = posetilac.Id;
        AddressId = posetilac.AddressId;
        AverageRating = posetilac.AverageRating;
        CardNumber = posetilac.CardNumber;
        FirstName = posetilac.FirstName;
        LastName = posetilac.LastName;
        DateOfBirth = posetilac.DateOfBirth.ToDateTime(TimeOnly.MinValue);
        Phone = posetilac.Phone;
        Email = posetilac.Email;
        MembershipYear = posetilac.MembershipYear.ToString();
        Status = posetilac.Status;

        if (adresa != null)
        {
            Street = adresa.Street;
            Number = adresa.Number;
            City = adresa.City;
            Country = adresa.Country;
        }
    }

    public Posetilac ToPosetilac()
    {
        return new Posetilac
        {
            Id = Id,
            AddressId = AddressId,
            AverageRating = AverageRating,
            CardNumber = CardNumber.Trim(),
            FirstName = FirstName.Trim(),
            LastName = LastName.Trim(),
            DateOfBirth = DateOnly.FromDateTime(DateOfBirth ?? DateTime.Today),
            Phone = Phone.Trim(),
            Email = Email.Trim(),
            MembershipYear = FieldValidator.ParseInteger(MembershipYear),
            Status = Status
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
            nameof(CardNumber) => ValidateCardNumber(),
            nameof(FirstName) => FieldValidator.Required(FirstName),
            nameof(LastName) => FieldValidator.Required(LastName),
            nameof(DateOfBirth) => FieldValidator.PastDate(DateOfBirth),
            nameof(Street) => FieldValidator.Required(Street),
            nameof(Number) => FieldValidator.Required(Number),
            nameof(City) => FieldValidator.Required(City),
            nameof(Country) => FieldValidator.Required(Country),
            nameof(Phone) => FieldValidator.Phone(Phone),
            nameof(Email) => FieldValidator.Email(Email),
            nameof(MembershipYear) => FieldValidator.IntegerInRange(MembershipYear, 1, MaxMembershipYear),
            _ => null
        };
    }

    private string? ValidateCardNumber()
    {
        string? error = FieldValidator.Required(CardNumber);
        if (error != null)
        {
            return error;
        }

        return IsCardNumberTaken(CardNumber.Trim()) ? "Ovaj broj članske karte već ima drugi posjetilac." : null;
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