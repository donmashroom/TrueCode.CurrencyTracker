using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TrueCode.UserService.Domain.Entities;
using TrueCode.UserService.Infrastructure.DbContexts.Configurations;
using TrueCode.UserService.Infrastructure.Options;

namespace TrueCode.UserService.Infrastructure.DbContexts;

public class UserDbContext : DbContext
{
    private readonly DbOptions _dbOptions;

    public UserDbContext(
        DbContextOptions<UserDbContext> options,
        IOptions<DbOptions> dbOptions) : base(options)
    {
        _dbOptions = dbOptions?.Value ?? throw new ArgumentNullException(nameof(dbOptions));
    }

    public DbSet<User> Users { get; set; }
    public DbSet<UserFavoriteCurrencies> UserFavoriteCurrencies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(_dbOptions.TableSchema);
        modelBuilder.HasAnnotation("Relational:CreateSchema", _dbOptions.TableSchema);

        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new UserFavoriteCurrenciesConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}