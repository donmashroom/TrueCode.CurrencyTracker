using Microsoft.EntityFrameworkCore;
using TrueCode.UserService.Domain.Entities;
using TrueCode.UserService.Domain.Repositories;
using TrueCode.UserService.Infrastructure.DbContexts;

namespace TrueCode.UserService.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UserDbContext _context;

    public UserRepository(UserDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        =>  await _context.Users.AsNoTracking()
            .Include(x => x.FavoriteCurrencies)
            .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

    public async Task<User?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        => await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

    public async Task<bool> ExistsAsync(string name, CancellationToken cancellationToken = default)
       => await _context.Users.AnyAsync(x => x.Name == name, cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _context.Users.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}