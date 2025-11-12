using Microsoft.AspNetCore.Mvc;
using KapakID.Infrastructure.Repositories;
using KapakID.Domain.Documents;

namespace KapakID.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly IDocumentRepository _docs;
    public DocumentsController(IDocumentRepository docs) => _docs = docs;

    [HttpGet("{ownerUserId}")]
    public async Task<IActionResult> GetByOwner(string ownerUserId, CancellationToken ct) =>
        Ok((await _docs.GetByOwnerAsync(ownerUserId, ct)).Select(d => new {
            d.Id, d.OwnerUserId, d.Type, d.Number, d.ExpirationDate, d.Verified
        }));

    public record CreateDocumentRequest(string OwnerUserId, DocumentType Type, string Number, DateTime? ExpirationDate);
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDocumentRequest req, CancellationToken ct)
    {
        var doc = new Document(req.OwnerUserId, req.Type, req.Number, req.ExpirationDate, false);
        await _docs.AddAsync(doc, ct);
        return CreatedAtAction(nameof(GetByOwner), new { ownerUserId = req.OwnerUserId }, new { doc.Id });
    }

    public record UpdateDocumentRequest(string? Number, DateTime? ExpirationDate, bool? Verified);
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateDocumentRequest req, CancellationToken ct)
    {
        var doc = await _docs.GetAsync(id, ct);
        if (doc is null) return NotFound();
        if (req.Number is not null) doc.UpdateNumber(req.Number);
        if (req.ExpirationDate != doc.ExpirationDate) doc.UpdateExpiration(req.ExpirationDate);
        if (req.Verified == true) doc.MarkVerified();
        await _docs.UpdateAsync(doc, ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var doc = await _docs.GetAsync(id, ct);
        if (doc is null) return NotFound();
        await _docs.DeleteAsync(doc, ct);
        return NoContent();
    }
}