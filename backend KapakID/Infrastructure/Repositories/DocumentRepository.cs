using KapakID.Domain.Documents;
using KapakID.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace KapakID.Infrastructure.Repositories;
public class DocumentRepository : IDocumentRepository
{
    private readonly KapakDbContext _db;
    public DocumentRepository(KapakDbContext db) => _db = db;
    public Task<Document?> GetAsync(Guid id, CancellationToken ct=default) =>
        _db.Documents.FirstOrDefaultAsync(d => d.Id == id, ct);
    public Task<List<Document>> GetByOwnerAsync(string ownerUserId, CancellationToken ct=default) =>
        _db.Documents.Where(d => d.OwnerUserId == ownerUserId).OrderByDescending(d=>d.CreatedAt).ToListAsync(ct);
    public async Task AddAsync(Document doc, CancellationToken ct=default) { _db.Documents.Add(doc); await _db.SaveChangesAsync(ct); }
    public async Task UpdateAsync(Document doc, CancellationToken ct=default) { _db.Documents.Update(doc); await _db.SaveChangesAsync(ct); }
    public async Task DeleteAsync(Document doc, CancellationToken ct=default) { _db.Documents.Remove(doc); await _db.SaveChangesAsync(ct); }
}