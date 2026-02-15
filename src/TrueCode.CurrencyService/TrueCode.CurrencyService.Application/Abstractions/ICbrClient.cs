namespace TrueCode.CurrencyService.Application.Abstractions;

public interface ICbrClient
{
    Task<string> GetDailyRatesXmlAsync(CancellationToken cancellationToken);
}