using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TrueCode.UserService.Domain.Entities;

namespace TrueCode.UserService.Infrastructure.DbContexts.Configurations;

public class UserFavoriteCurrenciesConfiguration : IEntityTypeConfiguration<UserFavoriteCurrencies>
{
    public void Configure(EntityTypeBuilder<UserFavoriteCurrencies> builder)
    {
        builder.HasKey(x => x.UserId);

        builder
            .Property(x => x.CurrenciesIds)
            .HasColumnType("integer[]");

        builder.HasOne(x => x.User)
            .WithOne(x => x.FavoriteCurrencies)
            .HasForeignKey<UserFavoriteCurrencies>(x => x.UserId);
    }
}
