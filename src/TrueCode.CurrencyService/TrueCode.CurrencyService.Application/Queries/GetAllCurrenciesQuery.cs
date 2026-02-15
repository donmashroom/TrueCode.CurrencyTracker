using MediatR;
using TrueCode.CurrencyService.Application.Commands;
using TrueCode.CurrencyService.Application.Dtos;
using TrueCode.CurrencyService.Domain.Entities;
using TrueCode.CurrencyService.Domain.Repositories;

namespace TrueCode.CurrencyService.Application.Queries;

public record GetAllCurrenciesQuery() : IRequest<List<CurrencyDto>>;

public class GetAllCurrenciesQueryHandler : IRequestHandler<GetAllCurrenciesQuery, List<CurrencyDto>>
{
    private readonly ICurrencyRepository _currencyRepository;

    public GetAllCurrenciesQueryHandler(ICurrencyRepository currencyRepository)
    {
        _currencyRepository = currencyRepository;
    }
    
    public async Task<List<CurrencyDto>> Handle(GetAllCurrenciesQuery command, CancellationToken cancellationToken)
    {
        var entityCurrencies = await _currencyRepository.GetAsync(cancellationToken);
        return entityCurrencies.Select(x => new CurrencyDto(x.Id, x.Name, x.Rate)).ToList();
    }
}
