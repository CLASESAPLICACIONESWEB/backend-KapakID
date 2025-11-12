using KapakID.Domain.Users;
using KapakID.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace KapakID.Infrastructure.Repositories;
public class UserRepository : IUserRepository
{
    private readonly KapakDbContext _db;
    public UserRepository(KapakDbContext db) => _db = db;
    public Task<User?> FindByUsernameAsync(string username, CancellationToken ct=default) =>
        _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username, ct);
    public async Task AddAsync(User user, CancellationToken ct=default)
    { _db.Users.Add(user); await _db.SaveChangesAsync(ct); }
}