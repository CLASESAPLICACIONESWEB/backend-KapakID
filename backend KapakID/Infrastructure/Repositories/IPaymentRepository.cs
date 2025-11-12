using KapakID.Domain.Payments;
namespace KapakID.Infrastructure.Repositories;
public interface IPaymentRepository
{
    Task<Payment?> GetAsync(Guid id, CancellationToken ct=default);
    Task<List<Payment>> GetByUserAsync(string userId, CancellationToken ct=default);
    Task AddAsync(Payment p, CancellationToken ct=default);
    Task UpdateAsync(Payment p, CancellationToken ct=default);
    Task DeleteAsync(Payment p, CancellationToken ct=default);
}