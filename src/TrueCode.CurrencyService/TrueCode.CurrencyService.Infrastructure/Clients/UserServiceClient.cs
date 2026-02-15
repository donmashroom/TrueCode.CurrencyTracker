using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TrueCode.CurrencyService.Application.Abstractions;
using TrueCode.CurrencyService.Infrastructure.Options;

namespace TrueCode.CurrencyService.Infrastructure.Clients;

public class UserServiceClient : IUserServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<UserServiceClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public UserServiceClient(
        HttpClient httpClient,
        ILogger<UserServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<List<int>> GetUserFavoriteCurrencyIdsAsync(
        Guid userId, 
        string token, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            _logger.LogDebug("Requesting favorite currency IDs for user {UserId} from UserService", userId);

            var response = await _httpClient.GetAsync($"/api/user/currencies", cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var userCurrencies = JsonSerializer.Deserialize<GetFavoriteCurrenciesUserResponse>(content, _jsonOptions);
                
                return userCurrencies?.CurrenciesIds ?? [];
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning("User {UserId} not found in UserService", userId);
                return [];
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                _logger.LogWarning("Unauthorized access to UserService for user {UserId}", userId);
                throw new UnauthorizedAccessException("Invalid token for UserService");
            }

            return [];
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error communicating with UserService for user {UserId}", userId);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error communicating with UserService for user {UserId}", userId);
            throw;
        }
    }

    public class GetFavoriteCurrenciesUserResponse
    {
        public string Name { get; set; }
        public List<int> CurrenciesIds { get; set; }
    }
}