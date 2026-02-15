using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TrueCode.UserService.Application.Abstractions;
using TrueCode.UserService.Domain.Repositories;
using TrueCode.UserService.Infrastructure.BackgroundServices;
using TrueCode.UserService.Infrastructure.DbContexts;
using TrueCode.UserService.Infrastructure.Options;
using TrueCode.UserService.Infrastructure.Providers;
using TrueCode.UserService.Infrastructure.Repositories;

namespace TrueCode.UserService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddInfrastructureOptions(configuration);
        services.AddInfrastructureDatabase(configuration);
        services.AddMemoryCache();
        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddSingleton<ITokenBlacklist, InMemoryTokenBlacklist>();
        return services;
    }

    private static IServiceCollection AddInfrastructureOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<DbOptions>(
            configuration.GetSection(nameof(DbOptions)));
        services.Configure<JwtOptions>(
            configuration.GetSection(nameof(JwtOptions)));
        return services;
    }

    private static IServiceCollection AddInfrastructureDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Регистрация DbContext
        services.AddDbContext<UserDbContext>((sp, options) =>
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

                    npgsqlOptions.MigrationsAssembly("TrueCode.UserService.Infrastructure");
                });
        });

        services.AddScoped<IUserRepository, UserRepository>();
        // services.AddHostedService<DbMigrationService>();
        return services;
    }

}