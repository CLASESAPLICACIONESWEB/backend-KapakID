using KapakID.Domain.Common;
namespace KapakID.Domain.Payments;
public enum PaymentMethod { Cash=0, Card=1, Transfer=2, Wallet=3 }
public class Payment : Entity
{
    public string UserId { get; private set; } = default!;
    public decimal Amount { get; private set; }
    public PaymentMethod Method { get; private set; }
    public string? Reference { get; private set; }
    private Payment(){}
    public Payment(string userId, decimal amount, PaymentMethod method, string? reference)
    { UserId = userId; Amount = amount; Method = method; Reference = reference; }
    public void Update(decimal amount, PaymentMethod method, string? reference)
    { Amount = amount; Method = method; Reference = reference; UpdatedAt = DateTime.UtcNow; }
}