using Microsoft.Extensions.Options;
using TrueCode.CurrencyService.Application.Abstractions;
using TrueCode.CurrencyService.Infrastructure.Options;

namespace TrueCode.CurrencyService.Infrastructure.Clients;

public class CbrClient : ICbrClient
{
    private readonly HttpClient _httpClient;

    public CbrClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    public async Task<string> GetDailyRatesXmlAsync(CancellationToken cancellationToken)
    {
        var response = await _httpClient.GetAsync(string.Empty, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(cancellationToken);
    }
}