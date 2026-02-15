namespace TrueCode.UserService.Application.Abstractions;

public interface ITokenBlacklist
{
    Task AddAsync(string token, DateTime expires);
    Task<bool> IsBlacklistedAsync(string token);
}
