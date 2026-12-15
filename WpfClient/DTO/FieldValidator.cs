using System.Globalization;
using System.Net.Mail;

namespace BookFair.WpfClient.DTO;

public static class FieldValidator
{
    private const char ForbiddenCharacter = '|';
    private const string AllowedPhoneCharacters = "0123456789+-/() ";
    private const string RequiredMessage = "Ovo polje je obavezno.";

    public static string? Required(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return RequiredMessage;
        }

        if (value.Contains(ForbiddenCharacter))
        {
            return $"Znak '{ForbiddenCharacter}' nije dozvoljen.";
        }

        return null;
    }

    public static string? Phone(string? value)
    {
        string? error = Required(value);
        if (error != null)
        {
            return error;
        }

        return value!.All(c => AllowedPhoneCharacters.Contains(c))
            ? null
            : "Telefon može sadržati samo cifre, razmak i znakove + - / ( ).";
    }

    public static string? Email(string? value)
    {
        string? error = Required(value);
        if (error != null)
        {
            return error;
        }

        string email = value!.Trim();
        return MailAddress.TryCreate(email, out MailAddress? address) && address.Address == email
            ? null
            : "Unesite ispravnu e-mejl adresu, npr. ime@primer.com.";
    }

    public static string? PastDate(DateTime? value)
    {
        if (value == null)
        {
            return RequiredMessage;
        }

        return value.Value.Date > DateTime.Today ? "Datum ne može biti u budućnosti." : null;
    }

    public static string? IntegerInRange(string? value, int min, int max)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return RequiredMessage;
        }

        return int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) && number >= min && number <= max
            ? null
            : $"Unesite cijeli broj od {min} do {max}.";
    }

    public static string? DecimalInRange(string? value, double min, double max)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return RequiredMessage;
        }

        return double.TryParse(value.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
               && double.IsFinite(number) && number >= min && number <= max
            ? null
            : $"Unesite broj od {min.ToString(CultureInfo.InvariantCulture)} do {max.ToString(CultureInfo.InvariantCulture)}.";
    }

    public static int ParseInteger(string value)
    {
        return int.Parse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture);
    }

    public static double ParseDecimal(string value)
    {
        return double.Parse(value.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture);
    }
}