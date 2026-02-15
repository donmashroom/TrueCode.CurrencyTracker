using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TrueCode.CurrencyService.Domain.Entities;
using TrueCode.CurrencyService.Infrastructure.DbContexts.Configurations;
using TrueCode.CurrencyService.Infrastructure.Options;

namespace TrueCode.CurrencyService.Infrastructure.DbContexts;

public class CurrencyDbContext : DbContext
{
    private readonly DbOptions _dbOptions;

    public CurrencyDbContext(
        DbContextOptions<CurrencyDbContext> options,
        IOptions<DbOptions> dbOptions) : base(options)
    {
        _dbOptions = dbOptions?.Value ?? throw new ArgumentNullException(nameof(dbOptions));
    }

    public DbSet<Currency> Currencies { get; set; }
    public DbSet<UpdateInfo> UpdateInfos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(_dbOptions.TableSchema);
        modelBuilder.HasAnnotation("Relational:CreateSchema", _dbOptions.TableSchema);

        modelBuilder.ApplyConfiguration(new CurrencyConfiguration());
        modelBuilder.ApplyConfiguration(new UpdateInfoConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}