namespace WarehouseModule.Domain.Validations;

public static class AddressValidator
{
    public const int StreetMinLength = 2;
    public const int StreetMaxLength = 200;

    public const int CityMinLength = 2;
    public const int CityMaxLength = 100;

    public const int StateMinLength = 2;
    public const int StateMaxLength = 100;

    public const int CountryMinLength = 2;
    public const int CountryMaxLength = 100;

    public const int PostalCodeMinLength = 2;
    public const int PostalCodeMaxLength = 20;

    public static bool IsStreetValid(string? street)
        => IsLengthValid(street, StreetMinLength, StreetMaxLength);

    public static bool IsCityValid(string? city)
        => IsLengthValid(city, CityMinLength, CityMaxLength);

    public static bool IsStateValid(string? state)
        => IsLengthValid(state, StateMinLength, StateMaxLength);

    public static bool IsCountryValid(string? country)
        => IsLengthValid(country, CountryMinLength, CountryMaxLength);

    public static bool IsPostalCodeValid(string? postalCode)
        => IsLengthValid(postalCode, PostalCodeMinLength, PostalCodeMaxLength);

    private static bool IsLengthValid(string? value, int min, int max)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var trimmed = value.Trim();
        return trimmed.Length >= min && trimmed.Length <= max;
    }
}
