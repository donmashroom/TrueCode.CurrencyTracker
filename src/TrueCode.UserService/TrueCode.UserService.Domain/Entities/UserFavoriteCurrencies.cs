namespace TrueCode.UserService.Domain.Entities;

public class UserFavoriteCurrencies
{
    public Guid UserId { get; set; }
    public int[] CurrenciesIds { get; set; }
    public User User { get; set; }
}