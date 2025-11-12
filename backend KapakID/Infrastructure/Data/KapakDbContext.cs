using Microsoft.EntityFrameworkCore;
using KapakID.Domain.Users;
using KapakID.Domain.Documents;
using KapakID.Domain.Payments;
using KapakID.Domain.Alerts;

namespace KapakID.Infrastructure.Data;
public class KapakDbContext : DbContext
{
    public KapakDbContext(DbContextOptions<KapakDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Alert> Alerts => Set<Alert>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.HasKey(x => x.Id);
            e.OwnsOne(x => x.Email, email => { email.Property(p => p.Value).HasColumnName("Email").IsRequired(); });
            e.Property(x => x.Username).IsRequired().HasMaxLength(50);
            e.Property(x => x.PasswordHash).IsRequired();
        });

        b.Entity<Document>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.OwnerUserId).IsRequired();
            e.Property(x => x.Number).IsRequired();
            e.Property(x => x.Type).IsRequired();
            e.HasIndex(x => new { x.OwnerUserId, x.Type });
        });

        b.Entity<Payment>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UserId).IsRequired();
            e.Property(x => x.Amount).HasPrecision(14,2);
            e.Property(x => x.Method).IsRequired();
        });

        b.Entity<Alert>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.UserId).IsRequired();
            e.Property(x => x.Type).IsRequired();
            e.Property(x => x.Message).IsRequired().HasMaxLength(280);
            e.HasIndex(x => new { x.UserId, x.Read });
        });

        base.OnModelCreating(b);
    }
}