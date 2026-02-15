using Microsoft.EntityFrameworkCore;
using TrueCode.CurrencyService.Domain.Entities;
using TrueCode.CurrencyService.Domain.Repositories;
using TrueCode.CurrencyService.Infrastructure.DbContexts;

namespace TrueCode.CurrencyService.Infrastructure.Repositories;

public class CurrencyRepository : ICurrencyRepository
{
    private readonly CurrencyDbContext _context;

    public CurrencyRepository(CurrencyDbContext context)
    {
        _context = context;
    }

    public async Task<List<Currency>> GetAsync(CancellationToken cancellationToken)
    {
        return await _context.Currencies
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Currency>> GetByIdsAsync(int[] ids, CancellationToken cancellationToken = default)
    {
        return await _context.Currencies
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Currency>> UpdateAsync(IEnumerable<Currency> currencies, CancellationToken cancellationToken)
    {
        var currenciesIdsFromDb = (await GetAsync(cancellationToken))
            .Select(x => x.Id)
            .ToList();

        var currenciesOnUpdate = currencies
            .Where(x => currenciesIdsFromDb.Contains(x.Id))
            .ToList();

        if (currenciesOnUpdate.Count > 0)
            _context.Currencies.UpdateRange(currenciesOnUpdate);

        var currenciesOnAdd = currencies
            .Where(x => !currenciesIdsFromDb.Contains(x.Id))
            .ToList();

        if (currenciesOnAdd.Count > 0)
            await _context.Currencies.AddRangeAsync(currenciesOnAdd, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return await GetAsync(cancellationToken);
    }
}