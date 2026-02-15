using MediatR;
using TrueCode.CurrencyService.Domain.Entities;
using TrueCode.CurrencyService.Domain.Providers;
using TrueCode.CurrencyService.Domain.Repositories;

namespace TrueCode.CurrencyService.Application.Commands;

public record UpdateCurrencyCommand() : IRequest<UpdateCurrencyResponse>;

public class UpdateCurrencyCommandHandler : IRequestHandler<UpdateCurrencyCommand, UpdateCurrencyResponse>
{
    private readonly ICurrencyRepository _currencyRepository;
    private readonly IUpdateInfoRepository _updateInfoRepository;
    private readonly ICurrencyProvider _currencyProvider;
    

    public UpdateCurrencyCommandHandler(
        ICurrencyProvider currencyProvider,
        ICurrencyRepository currencyRepository,
        IUpdateInfoRepository updateInfoRepository)
    {
        _currencyProvider = currencyProvider;
        _currencyRepository = currencyRepository;
        _updateInfoRepository = updateInfoRepository;
    }
    
    public async Task<UpdateCurrencyResponse> Handle(UpdateCurrencyCommand command, CancellationToken cancellationToken)
    {
        var currencies = await _currencyProvider.GetCurrenciesAsync(cancellationToken);
        await _currencyRepository.UpdateAsync(currencies.ToList(), cancellationToken);
        await _updateInfoRepository.AddAsync(
            new UpdateInfo()
            {
                CurrenciesUpdated = DateTime.Now.ToUniversalTime(),
                Count = currencies.Count
            },
            cancellationToken);
        return new UpdateCurrencyResponse(true, [], 0);
    }
}
