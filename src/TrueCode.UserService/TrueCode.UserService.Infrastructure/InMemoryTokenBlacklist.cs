using Microsoft.Extensions.Caching.Memory;
using TrueCode.UserService.Application.Abstractions;

namespace TrueCode.UserService.Infrastructure;

public class InMemoryTokenBlacklist : ITokenBlacklist
{
    private readonly MemoryCache _cache = new(new MemoryCacheOptions());

    public Task AddAsync(string token, DateTime expires)
    {
        _cache.Set(token, true, expires);
        return Task.CompletedTask;
    }

    public Task<bool> IsBlacklistedAsync(string token)
    {
        return Task.FromResult(_cache.TryGetValue(token, out _));
    }
}
