using Microsoft.AspNetCore.Mvc;
using KapakID.Infrastructure.Repositories;
using KapakID.Domain.Alerts;

namespace KapakID.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlertsController : ControllerBase
{
    private readonly IAlertRepository _alerts;
    public AlertsController(IAlertRepository alerts) => _alerts = alerts;

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetByUser(string userId, CancellationToken ct) =>
        Ok((await _alerts.GetByUserAsync(userId, ct)).Select(a => new {
            a.Id, a.UserId, a.Type, a.Message, a.Read, a.CreatedAt
        }));

    public record CreateAlertRequest(string UserId, AlertType Type, string Message);
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAlertRequest req, CancellationToken ct)
    {
        var a = new Alert(req.UserId, req.Type, req.Message);
        await _alerts.AddAsync(a, ct);
        return CreatedAtAction(nameof(GetByUser), new { userId = req.UserId }, new { a.Id });
    }

    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken ct)
    {
        var a = await _alerts.GetAsync(id, ct);
        if (a is null) return NotFound();
        a.MarkRead();
        await _alerts.UpdateAsync(a, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var a = await _alerts.GetAsync(id, ct);
        if (a is null) return NotFound();
        await _alerts.DeleteAsync(a, ct);
        return NoContent();
    }
}