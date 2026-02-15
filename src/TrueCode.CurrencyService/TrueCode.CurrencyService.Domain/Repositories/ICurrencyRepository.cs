using TrueCode.CurrencyService.Domain.Entities;

namespace TrueCode.CurrencyService.Domain.Repositories;

public interface ICurrencyRepository
{
    Task<List<Currency>> GetAsync(CancellationToken cancellationToken = default);
    Task<List<Currency>> GetByIdsAsync(int[] ids, CancellationToken cancellationToken = default);
    Task<List<Currency>> UpdateAsync(
        IEnumerable<Currency> currencies,
        CancellationToken cancellationToken = default);
}