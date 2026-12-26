using FeatureFlags.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FeatureFlags.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Flag> Flags => Set<Flag>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder b) =>
        b.Entity<Flag>().HasIndex(f => f.Key).IsUnique();
}
