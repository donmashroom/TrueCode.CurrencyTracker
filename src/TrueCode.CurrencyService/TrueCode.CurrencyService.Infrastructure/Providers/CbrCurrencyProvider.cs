using Microsoft.Extensions.Logging;
using TrueCode.CurrencyService.Application.Abstractions;
using TrueCode.CurrencyService.Domain.Entities;
using TrueCode.CurrencyService.Domain.Providers;
using TrueCode.CurrencyService.Infrastructure.Clients;
using TrueCode.CurrencyService.Infrastructure.Services;

namespace TrueCode.CurrencyService.Infrastructure.Providers;

public class CbrCurrencyProvider : ICurrencyProvider
{
    private readonly ICbrClient _cbrClient;
    private readonly ICurrencyParserService _xmlParser;
    private readonly ILogger<CbrCurrencyProvider> _logger;

    public CbrCurrencyProvider(
        ICbrClient cbrClient,
        ICurrencyParserService xmlParser,
        ILogger<CbrCurrencyProvider> logger)
    {
        _cbrClient = cbrClient;
        _xmlParser = xmlParser;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<Currency>> GetCurrenciesAsync(CancellationToken cancellationToken)
    {
        try
        {
            var xml = await _cbrClient.GetDailyRatesXmlAsync(cancellationToken);
            var currencies = _xmlParser.Parse(xml);
            return currencies;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch currencies from CBR");
            throw new Exception("Unable to fetch currency rates", ex);
        }
    }
}