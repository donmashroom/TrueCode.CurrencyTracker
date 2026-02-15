using MediatR;
using Microsoft.Extensions.Logging;
using TrueCode.CurrencyService.Application.Abstractions;
using TrueCode.CurrencyService.Application.Dtos;
using TrueCode.CurrencyService.Domain.Repositories;

namespace TrueCode.CurrencyService.Application.Queries;

public record GetUserFavoriteCurrenciesQuery(Guid UserId, string Token) : IRequest<List<CurrencyDto>>;

public class GetUserFavoriteCurrenciesQueryHandler : IRequestHandler<GetUserFavoriteCurrenciesQuery, List<CurrencyDto>>
{
    private readonly ICurrencyRepository _currencyRepository;
    private readonly IUserServiceClient _userServiceClient;

    private readonly ILogger<GetUserFavoriteCurrenciesQueryHandler> _logger;

    public GetUserFavoriteCurrenciesQueryHandler(
        ICurrencyRepository currencyRepository,
        IUserServiceClient userServiceClient,
        ILogger<GetUserFavoriteCurrenciesQueryHandler> logger)
    {
        _currencyRepository = currencyRepository;
        _userServiceClient = userServiceClient;
        _logger = logger;
    }

    public async Task<List<CurrencyDto>> Handle(GetUserFavoriteCurrenciesQuery request, CancellationToken cancellationToken)
    {
        var favoriteIds = await _userServiceClient
            .GetUserFavoriteCurrencyIdsAsync(request.UserId, request.Token, cancellationToken);

        if (!favoriteIds.Any())
            return [];

        var currencies = await _currencyRepository.GetByIdsAsync(favoriteIds.ToArray(), cancellationToken);

        _logger.LogInformation("Returning {Count} favorite currencies for user {UserId}", currencies.Count(), request.UserId);

        var result = currencies.Select(x => new CurrencyDto(x.Id, x.Name, x.Rate)).ToList();
        return result;
    }
}