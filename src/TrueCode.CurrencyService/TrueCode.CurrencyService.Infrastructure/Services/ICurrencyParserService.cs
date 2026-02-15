using TrueCode.CurrencyService.Domain.Entities;

namespace TrueCode.CurrencyService.Infrastructure.Services;

public interface ICurrencyParserService
{
    /// <summary>
    /// Парсит результат запроса курса валют.
    /// </summary>
    /// <param name="xmlContent">Строка в xml формате.</param>
    IReadOnlyCollection<Currency> Parse(string xmlContent);
}