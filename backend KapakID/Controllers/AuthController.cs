using Microsoft.AspNetCore.Mvc;
using KapakID.Application.Auth;
using KapakID.Infrastructure.Repositories;
using KapakID.Infrastructure.Security;
using KapakID.Domain.Users;

namespace KapakID.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _users;
    public AuthController(IUserRepository users) => _users = users;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto, CancellationToken ct)
    {
        var existing = await _users.FindByUsernameAsync(dto.Username, ct);
        if (existing is not null) return Conflict(new { message = "username_taken" });

        var user = new User(dto.Username, Email.Create(dto.Email), PasswordHasher.Hash(dto.Password), dto.FullName);
        await _users.AddAsync(user, ct);
        return CreatedAtAction(nameof(Register), new { id = user.Id }, new { user.Id, user.Username, Email = user.Email.ToString(), user.FullName });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto, CancellationToken ct)
    {
        var user = await _users.FindByUsernameAsync(dto.Username, ct);
        if (user is null) return Unauthorized(new { message = "invalid_credentials" });
        if (!PasswordHasher.Verify(dto.Password, user.PasswordHash)) return Unauthorized(new { message = "invalid_credentials" });
        return Ok(new { token = $"fake-token-{user.Id}", username = user.Username, fullName = user.FullName });
    }
}