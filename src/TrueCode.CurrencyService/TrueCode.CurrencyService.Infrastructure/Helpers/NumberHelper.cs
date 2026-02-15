using System.Globalization;

namespace TrueCode.CurrencyService.Infrastructure.Helpers;

public static class NumberHelper
{
    public static readonly CultureInfo RussianCulture = new("ru-RU");

    /// <summary>
    /// Парсит число из формата ЦБ РФ в decimal
    /// </summary>
    public static decimal Parse(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0;

        value = value.Trim();

        if (decimal.TryParse(value, NumberStyles.Any, RussianCulture, out var result))
        {
            return result;
        }

        // Вариант 2: Научная нотация с запятой (6,00943E-05)
        if (value.Contains('E') || value.Contains('e'))
        {
            return Convert.ToDecimal(value);
        }

        var withDot = value.Replace(',', '.');
        if (decimal.TryParse(withDot, NumberStyles.Any | NumberStyles.AllowExponent, 
            CultureInfo.InvariantCulture, out result))
        {
            return result;
        }

        throw new FormatException($"Cannot parse CBR number: '{value}'");
    }
}