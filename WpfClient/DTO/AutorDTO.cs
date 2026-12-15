// Po uzoru na vezbe 5 (CRUDExample, DTO/VehicleDTO.cs)
using System.ComponentModel;
using BookFair.Core.Models;

namespace BookFair.WpfClient.DTO;

public class AutorDTO : INotifyPropertyChanged
{
    private string _firstName = string.Empty;
    private string _lastName = string.Empty;
    private string _idCardNumber = string.Empty;
    private DateTime? _dateOfBirth;
    private string _email = string.Empty;

    public int Id { get; set; }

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

    public string IdCardNumber
    {
        get => _idCardNumber;
        set
        {
            if (value != _idCardNumber)
            {
                _idCardNumber = value;
                OnPropertyChanged(nameof(IdCardNumber));
            }
        }
    }

    public DateTime? DateOfBirth
    {
        get => _dateOfBirth;
        set
        {
            if (value != _dateOfBirth)
            {
                _dateOfBirth = value;
                OnPropertyChanged(nameof(DateOfBirth));
            }
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (value != _email)
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }
    }

    public AutorDTO()
    {
    }

    public AutorDTO(Autor autor)
    {
        Id = autor.Id;
        FirstName = autor.FirstName;
        LastName = autor.LastName;
        IdCardNumber = autor.IdCardNumber;
        DateOfBirth = autor.DateOfBirth.ToDateTime(TimeOnly.MinValue);
        Email = autor.Email;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}