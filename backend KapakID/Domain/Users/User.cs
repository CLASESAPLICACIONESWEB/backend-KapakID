using KapakID.Domain.Common;
using KapakID.Domain.Users;
namespace KapakID.Domain.Users;
public class User : Entity
{
    public string Username { get; private set; } = default!;
    public Email Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public string? FullName { get; private set; }
    private User(){}
    public User(string username, Email email, string passwordHash, string? fullName)
    {
        Username = username; Email = email; PasswordHash = passwordHash; FullName = fullName;
    }
    public void ChangeName(string? name){ FullName = name; UpdatedAt = DateTime.UtcNow; }
}