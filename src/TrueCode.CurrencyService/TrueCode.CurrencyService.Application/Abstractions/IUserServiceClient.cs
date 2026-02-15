namespace TrueCode.CurrencyService.Application.Abstractions;

/// <summary>
/// Клиент для взаимодействия с UserService
/// </summary>
public interface IUserServiceClient
{
    /// <summary>
    /// Получить ID избранных валют пользователя
    /// </summary>
    /// <param name="userId">ID пользователя</param>
    /// <param name="token">JWT токен для авторизации</param>
    Task<List<int>> GetUserFavoriteCurrencyIdsAsync(Guid userId, string token, CancellationToken cancellationToken = default);
}