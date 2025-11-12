using KapakID.Domain.Alerts;
namespace KapakID.Infrastructure.Repositories;
public interface IAlertRepository
{
    Task<Alert?> GetAsync(Guid id, CancellationToken ct=default);
    Task<List<Alert>> GetByUserAsync(string userId, CancellationToken ct=default);
    Task AddAsync(Alert a, CancellationToken ct=default);
    Task UpdateAsync(Alert a, CancellationToken ct=default);
    Task DeleteAsync(Alert a, CancellationToken ct=default);
}