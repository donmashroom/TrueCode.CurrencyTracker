namespace TrueCode.UserService.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public UserFavoriteCurrencies FavoriteCurrencies { get; set; }
}