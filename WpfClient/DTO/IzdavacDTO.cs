// Po uzoru na vezbe 5 (CRUDExample, DTO/VehicleDTO.cs)
using System.ComponentModel;
using BookFair.Core.Models;

namespace BookFair.WpfClient.DTO;

public class IzdavacDTO : INotifyPropertyChanged
{
    private string _code = string.Empty;
    private string _name = string.Empty;
    private string _headAuthor = string.Empty;

    public int Id { get; set; }

    public string Code
    {
        get => _code;
        set
        {
            if (value != _code)
            {
                _code = value;
                OnPropertyChanged(nameof(Code));
            }
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            if (value != _name)
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
    }

    public string HeadAuthor
    {
        get => _headAuthor;
        set
        {
            if (value != _headAuthor)
            {
                _headAuthor = value;
                OnPropertyChanged(nameof(HeadAuthor));
            }
        }
    }

    public IzdavacDTO()
    {
    }

    public IzdavacDTO(Izdavac izdavac, Autor? sef)
    {
        Id = izdavac.Id;
        Code = izdavac.Code;
        Name = izdavac.Name;
        HeadAuthor = sef == null ? "-" : $"{sef.FirstName} {sef.LastName}";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}