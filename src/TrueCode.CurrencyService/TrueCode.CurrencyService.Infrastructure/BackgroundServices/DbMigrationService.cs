using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TrueCode.CurrencyService.Infrastructure.DbContexts;

namespace TrueCode.CurrencyService.Infrastructure.Services;

public class DbMigrationService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DbMigrationService> _logger;

    public DbMigrationService(IServiceProvider serviceProvider, ILogger<DbMigrationService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken token)
    {
        try
        {
            _logger.LogInformation("Starting database migration...");

            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<CurrencyDbContext>();
            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync(token);

            if (pendingMigrations.Any())
            {
                _logger.LogInformation("Applying {Count} pending migrations...", pendingMigrations.Count());

                // Применяем только недостающие миграции
                await dbContext.Database.MigrateAsync(token);

                _logger.LogInformation("Migrations applied successfully");
            }
            else
            {
                _logger.LogInformation("Database is up to date. No migrations to apply.");
            }

            _logger.LogInformation("Database migration completed.");
        }
        catch (Npgsql.PostgresException exception)
        {
            _logger.LogWarning(exception, "Postgres error.");
        }

        _logger.LogInformation("Database migration completed.");
    }

    public Task StopAsync(CancellationToken token) => Task.CompletedTask;
}