using System.Text.RegularExpressions;
namespace KapakID.Domain.Users;
public class Email
{
    public string Value { get; }
    private Email(string value) => Value = value;
    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Email required");
        var rx = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        if (!rx.IsMatch(value)) throw new ArgumentException("Invalid email format");
        return new Email(value.Trim().ToLowerInvariant());
    }
    public override string ToString() => Value;
    public override bool Equals(object? obj) => obj is Email e && e.Value == Value;
    public override int GetHashCode() => Value.GetHashCode();
}