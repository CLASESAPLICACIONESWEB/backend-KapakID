using KapakID.Domain.Common;
namespace KapakID.Domain.Documents;
public class Document : Entity
{
    public string OwnerUserId { get; private set; } = default!;
    public DocumentType Type { get; private set; }
    public string Number { get; private set; } = default!;
    public DateTime? ExpirationDate { get; private set; }
    public bool Verified { get; private set; }
    private Document(){}
    public Document(string ownerUserId, DocumentType type, string number, DateTime? expiration, bool verified=false)
    {
        OwnerUserId = ownerUserId; Type = type; Number = number; ExpirationDate = expiration; Verified = verified;
    }
    public void MarkVerified() => Verified = true;
    public void UpdateNumber(string number){ Number = number; UpdatedAt = DateTime.UtcNow; }
    public void UpdateExpiration(DateTime? expiration){ ExpirationDate = expiration; UpdatedAt = DateTime.UtcNow; }
}