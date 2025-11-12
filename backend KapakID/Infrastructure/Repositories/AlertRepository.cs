using KapakID.Domain.Alerts;
using KapakID.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace KapakID.Infrastructure.Repositories;
public class AlertRepository : IAlertRepository
{
    private readonly KapakDbContext _db;
    public AlertRepository(KapakDbContext db) => _db = db;
    public Task<Alert?> GetAsync(Guid id, CancellationToken ct=default) =>
        _db.Alerts.FirstOrDefaultAsync(a => a.Id == id, ct);
    public Task<List<Alert>> GetByUserAsync(string userId, CancellationToken ct=default) =>
        _db.Alerts.Where(a => a.UserId == userId).OrderByDescending(a=>a.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Alert a, CancellationToken ct=default) { _db.Alerts.Add(a); await _db.SaveChangesAsync(ct); }
    public async Task UpdateAsync(Alert a, CancellationToken ct=default) { _db.Alerts.Update(a); await _db.SaveChangesAsync(ct); }
    public async Task DeleteAsync(Alert a, CancellationToken ct=default) { _db.Alerts.Remove(a); await _db.SaveChangesAsync(ct); }
}