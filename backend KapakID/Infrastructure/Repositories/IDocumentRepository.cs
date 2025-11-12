using KapakID.Domain.Documents;
namespace KapakID.Infrastructure.Repositories;
public interface IDocumentRepository
{
    Task<Document?> GetAsync(Guid id, CancellationToken ct=default);
    Task<List<Document>> GetByOwnerAsync(string ownerUserId, CancellationToken ct=default);
    Task AddAsync(Document doc, CancellationToken ct=default);
    Task UpdateAsync(Document doc, CancellationToken ct=default);
    Task DeleteAsync(Document doc, CancellationToken ct=default);
}