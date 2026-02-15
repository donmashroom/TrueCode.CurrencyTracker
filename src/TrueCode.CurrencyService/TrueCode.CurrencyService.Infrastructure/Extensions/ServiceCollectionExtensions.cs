using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TrueCode.CurrencyService.Application.Abstractions;
using TrueCode.CurrencyService.Domain.Providers;
using TrueCode.CurrencyService.Domain.Repositories;
using TrueCode.CurrencyService.Infrastructure.BackgroundServices;
using TrueCode.CurrencyService.Infrastructure.Clients;
using TrueCode.CurrencyService.Infrastructure.DbContexts;
using TrueCode.CurrencyService.Infrastructure.Options;
using TrueCode.CurrencyService.Infrastructure.Providers;
using TrueCode.CurrencyService.Infrastructure.Repositories;
using TrueCode.CurrencyService.Infrastructure.Services;

namespace TrueCode.CurrencyService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Для чтения из тела ответа xml в кодировке win-1251.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Encoding.GetEncoding("windows-1251");
        
        services.AddInfrastructureOptions(configuration);
        services.AddInfrastructureDatabase(configuration);
        services.AddInfrastructureHttpClients();
        services.AddInfrastructureServices();
        services.AddInfrastructureBackgroundServices();
        return services;
    }

    private static IServiceCollection AddInfrastructureOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<DbOptions>(
            configuration.GetSection(nameof(DbOptions)));
        services.Configure<CbrClientOptions>(
            configuration.GetSection(nameof(CbrClientOptions)));
        services.Configure<UserServiceOptions>(
            configuration.GetSection(nameof(UserServiceOptions)));
        services.Configure<CurrencyUpdaterOptions>(
            configuration.GetSection(nameof(CurrencyUpdaterOptions)));

        return services;
    }

    private static IServiceCollection AddInfrastructureDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Регистрация DbContext
        services.AddDbContext<CurrencyDbContext>((sp, options) =>
        {
            var dbOptions = sp.GetRequiredService<IOptions<DbOptions>>().Value;

            options.UseNpgsql(
                dbOptions.ConnectionString,
                npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: dbOptions.RetryOnFailure,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorCodesToAdd: null);

                    npgsqlOptions.MigrationsAssembly("TrueCode.CurrencyService.Infrastructure");
                });
        });

        services.AddScoped<ICurrencyRepository, CurrencyRepository>();
        services.AddScoped<IUpdateInfoRepository, UpdateInfoRepository>();

        // services.AddHostedService<DbMigrationService>();
        return services;
    }

    private static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services)
    {
        services.AddScoped<ICurrencyParserService, CurrencyParserService>();
        // Бизнес-провайдеры
        services.AddScoped<ICurrencyProvider, CbrCurrencyProvider>();
        return services;
    }

    private static IServiceCollection AddInfrastructureBackgroundServices(
        this IServiceCollection services)
    {
        services.AddHostedService<CurrencyUpdaterHostedService>();
        return services;
    }

    private static IServiceCollection AddInfrastructureHttpClients(
        this IServiceCollection services)
    {
        services.AddHttpClient<ICbrClient, CbrClient>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<CbrClientOptions>>().Value;
            client.BaseAddress = new Uri(options.Url);
        });

        services.AddHttpClient<IUserServiceClient, UserServiceClient>((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<UserServiceOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        return services;
    }
}