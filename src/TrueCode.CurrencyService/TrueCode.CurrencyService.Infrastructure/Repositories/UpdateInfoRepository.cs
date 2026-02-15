using Microsoft.EntityFrameworkCore;
using TrueCode.CurrencyService.Domain.Entities;
using TrueCode.CurrencyService.Domain.Repositories;
using TrueCode.CurrencyService.Infrastructure.DbContexts;

namespace TrueCode.CurrencyService.Infrastructure.Repositories;

public class UpdateInfoRepository : IUpdateInfoRepository
{
    private readonly CurrencyDbContext _context;

    public UpdateInfoRepository(CurrencyDbContext context)
    {
        _context = context;
    }

    public async Task<UpdateInfo> AddAsync(UpdateInfo updateInfo, CancellationToken cancellationToken)
    {
        await _context.UpdateInfos.AddAsync(updateInfo, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return await GetLastAsync(cancellationToken);
    }

    public async Task<UpdateInfo> GetLastAsync(CancellationToken cancellationToken)
    {
        return await _context.UpdateInfos
            .AsNoTracking()
            .OrderByDescending(x => x.CurrenciesUpdated)
            .FirstAsync(cancellationToken);
    }
}