using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrueCode.CurrencyService.Domain.Entities;

namespace TrueCode.CurrencyService.Infrastructure.DbContexts.Configurations;

public class UpdateInfoConfiguration : IEntityTypeConfiguration<UpdateInfo>
{
    public void Configure(EntityTypeBuilder<UpdateInfo> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Count);
        builder.Property(t => t.CurrenciesUpdated);
        builder.HasIndex(h => h.CurrenciesUpdated);

    }
}