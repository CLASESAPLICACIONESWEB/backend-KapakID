using KapakID.Domain.Common;
namespace KapakID.Domain.Alerts;
public enum AlertType { Info=0, Warning=1, Success=2, Danger=3 }
public class Alert : Entity
{
    public string UserId { get; private set; } = default!;
    public AlertType Type { get; private set; }
    public string Message { get; private set; } = default!;
    public bool Read { get; private set; }
    private Alert(){}
    public Alert(string userId, AlertType type, string message, bool read=false)
    { UserId = userId; Type = type; Message = message; Read = read; }
    public void MarkRead(){ Read = true; UpdatedAt = DateTime.UtcNow; }
}