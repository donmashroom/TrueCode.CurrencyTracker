using TrueCode.CurrencyService.Domain.Entities;

namespace TrueCode.CurrencyService.Domain.Repositories;

public interface IUpdateInfoRepository
{
    Task<UpdateInfo> AddAsync(UpdateInfo updateInfo, CancellationToken cancellationToken = default);
    Task<UpdateInfo> GetLastAsync(CancellationToken cancellationToken = default);
}