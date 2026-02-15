using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TrueCode.CurrencyService.Application.Commands;
using TrueCode.CurrencyService.Infrastructure.Options;

namespace TrueCode.CurrencyService.Infrastructure.BackgroundServices;

public class CurrencyUpdaterHostedService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<CurrencyUpdaterHostedService> _logger;
    private readonly TimeSpan _period;
    private int _executionCount;

    public CurrencyUpdaterHostedService(
        IServiceProvider services,
        ILogger<CurrencyUpdaterHostedService> logger,
        IOptions<CurrencyUpdaterOptions> options)
    {
        _services = services;
        _logger = logger;
        _period = TimeSpan.FromMinutes(options.Value.PeriodRunInMinutes);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Currency updater started. Period: {Period}", _period);

        // Запускаем сразу при старте
        await UpdateCurrenciesAsync(stoppingToken);

        using var timer = new PeriodicTimer(_period);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await UpdateCurrenciesAsync(stoppingToken);
        }
    }

    private async Task UpdateCurrenciesAsync(CancellationToken cancellationToken)
    {
        try
        {
            _executionCount++;

            using var scope = _services.CreateScope();
            var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

            var result = await mediator.Send(new UpdateCurrencyCommand(), cancellationToken);

            _logger.LogInformation(
                "Execution #{Count}: Updated {Count} currencies",
                _executionCount,
                result.Amount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in execution #{Count}", _executionCount);
        }
    }
}