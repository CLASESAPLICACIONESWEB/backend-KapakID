using KapakID.Domain.Users;
namespace KapakID.Infrastructure.Repositories;
public interface IUserRepository
{
    Task<User?> FindByUsernameAsync(string username, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
}