using Microsoft.EntityFrameworkCore;

namespace Models;
public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<UserData> UserData { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserData>().HasNoKey();
    }
}