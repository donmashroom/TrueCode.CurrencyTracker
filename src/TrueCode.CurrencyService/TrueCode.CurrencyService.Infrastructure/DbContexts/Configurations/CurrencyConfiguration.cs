using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrueCode.CurrencyService.Domain.Entities;

namespace TrueCode.CurrencyService.Infrastructure.DbContexts.Configurations;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name);
        builder.Property(c => c.Rate);
    }
}