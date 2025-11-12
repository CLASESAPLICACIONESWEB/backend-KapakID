using Microsoft.AspNetCore.Mvc;
using KapakID.Infrastructure.Repositories;
using KapakID.Domain.Payments;

namespace KapakID.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentRepository _payments;
    public PaymentsController(IPaymentRepository payments) => _payments = payments;

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetByUser(string userId, CancellationToken ct) =>
        Ok((await _payments.GetByUserAsync(userId, ct)).Select(p => new {
            p.Id, p.UserId, p.Amount, p.Method, p.Reference, p.CreatedAt
        }));

    public record CreatePaymentRequest(string UserId, decimal Amount, PaymentMethod Method, string? Reference);
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePaymentRequest req, CancellationToken ct)
    {
        var p = new Payment(req.UserId, req.Amount, req.Method, req.Reference);
        await _payments.AddAsync(p, ct);
        return CreatedAtAction(nameof(GetByUser), new { userId = req.UserId }, new { p.Id });
    }

    public record UpdatePaymentRequest(decimal Amount, PaymentMethod Method, string? Reference);
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePaymentRequest req, CancellationToken ct)
    {
        var p = await _payments.GetAsync(id, ct);
        if (p is null) return NotFound();
        p.Update(req.Amount, req.Method, req.Reference);
        await _payments.UpdateAsync(p, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var p = await _payments.GetAsync(id, ct);
        if (p is null) return NotFound();
        await _payments.DeleteAsync(p, ct);
        return NoContent();
    }
}