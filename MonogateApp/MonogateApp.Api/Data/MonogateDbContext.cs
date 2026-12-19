using Microsoft.EntityFrameworkCore;
using MonogateApp.Api.Data.Entities;

namespace MonogateApp.Api.Data;

public class MonogateDbContext(DbContextOptions<MonogateDbContext> options) : DbContext(options)
{
    private const int UsernameMaxLength = 50;

    public DbSet<AppUser> AppUsers => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
            {
                entity.ToTable("app_user");
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Username).HasMaxLength(UsernameMaxLength);
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("now()");
            });
    }
}