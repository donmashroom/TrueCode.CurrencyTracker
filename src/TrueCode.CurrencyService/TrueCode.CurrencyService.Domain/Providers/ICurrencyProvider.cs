using TrueCode.CurrencyService.Domain.Entities;

namespace TrueCode.CurrencyService.Domain.Providers;

/// <summary>
/// Бизнес интерфейс, возвращает курс валют.
/// </summary>
public interface ICurrencyProvider
{
    Task<IReadOnlyCollection<Currency>> GetCurrenciesAsync(CancellationToken cancellationToken);
}