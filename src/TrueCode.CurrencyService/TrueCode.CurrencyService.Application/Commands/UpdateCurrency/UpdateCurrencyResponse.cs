using TrueCode.CurrencyService.Application.Dtos;

namespace TrueCode.CurrencyService.Application.Commands;

/// <summary>
/// Результат отработки обновления курса валют.
/// </summary>
/// <param name="IsSuccess">Прошло ли обновление успешно.</param>
/// <param name="Currencies">Список полученных валют.</param>
/// <param name="Amount">Количество обновленных курсов валют.</param>
public record UpdateCurrencyResponse(bool IsSuccess, IReadOnlyCollection<CurrencyDto> Currencies, decimal Amount);