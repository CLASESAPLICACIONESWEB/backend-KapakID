using KapakID.Domain.Payments;
using KapakID.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace KapakID.Infrastructure.Repositories;
public class PaymentRepository : IPaymentRepository
{
    private readonly KapakDbContext _db;
    public PaymentRepository(KapakDbContext db) => _db = db;
    public Task<Payment?> GetAsync(Guid id, CancellationToken ct=default) =>
        _db.Payments.FirstOrDefaultAsync(p => p.Id == id, ct);
    public Task<List<Payment>> GetByUserAsync(string userId, CancellationToken ct=default) =>
        _db.Payments.Where(p => p.UserId == userId).OrderByDescending(p=>p.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Payment p, CancellationToken ct=default) { _db.Payments.Add(p); await _db.SaveChangesAsync(ct); }
    public async Task UpdateAsync(Payment p, CancellationToken ct=default) { _db.Payments.Update(p); await _db.SaveChangesAsync(ct); }
    public async Task DeleteAsync(Payment p, CancellationToken ct=default) { _db.Payments.Remove(p); await _db.SaveChangesAsync(ct); }
}