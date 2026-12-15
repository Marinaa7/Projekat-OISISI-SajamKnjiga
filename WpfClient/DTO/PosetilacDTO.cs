// Po uzoru na vezbe 5 (CRUDExample, DTO/VehicleDTO.cs)
using System.ComponentModel;
using BookFair.Core.Models;

namespace BookFair.WpfClient.DTO;

public class PosetilacDTO : INotifyPropertyChanged
{
    private string _cardNumber = string.Empty;
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _address = string.Empty;
    private MembershipStatus _status = MembershipStatus.R;

    public int Id { get; set; }

    public string CardNumber
    {
        get => _cardNumber;
        set
        {
            if (value != _cardNumber)
            {
                _cardNumber = value;
                OnPropertyChanged(nameof(CardNumber));
            }
        }
    }

    public string FirstName
    {
        get => _firstName;
        set
        {
            if (value != _firstName)
            {
                _firstName = value;
                OnPropertyChanged(nameof(FirstName));
            }
        }
    }

    public string LastName
    {
        get => _lastName;
        set
        {
            if (value != _lastName)
            {
                _lastName = value;
                OnPropertyChanged(nameof(LastName));
            }
        }
    }

    public string Address
    {
        get => _address;
        set
        {
            if (value != _address)
            {
                _address = value;
                OnPropertyChanged(nameof(Address));
            }
        }
    }

    public MembershipStatus Status
    {
        get => _status;
        set
        {
            if (value != _status)
            {
                _status = value;
                OnPropertyChanged(nameof(Status));
                OnPropertyChanged(nameof(StatusText));
            }
        }
    }

    public string StatusText => Status == MembershipStatus.V ? "VIP" : "Redovan";

    public PosetilacDTO()
    {
    }

    public PosetilacDTO(Posetilac posetilac, Adresa? adresa)
    {
        Id = posetilac.Id;
        CardNumber = posetilac.CardNumber;
        FirstName = posetilac.FirstName;
        LastName = posetilac.LastName;
        Address = adresa == null ? "-" : $"{adresa.Street} {adresa.Number}, {adresa.City}, {adresa.Country}";
        Status = posetilac.Status;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}