//AppDbContext.cs
using Microsoft.EntityFrameworkCore;

namespace AQIP_WebAPI.Models
{
    public class AppDbContext : DbContext
    {
        // Constructor for Dependency Injection
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets for your tables
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<AqipActivity> AqipActivities { get; set; } = null!;

        // Optional: configure table properties if needed
        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<AqipActivity>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.AqipActivityPlanned);
        entity.Property(e => e.DepartmentName);
        entity.Property(e => e.CreatedBy);
        entity.Property(e => e.Status);
        entity.Property(e => e.ApprovedBy);
    });

    modelBuilder.Entity<User>(entity =>
    {
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Username).IsRequired();
        entity.Property(e => e.Password).IsRequired();
        entity.Property(e => e.Department).IsRequired();
        entity.Property(e => e.Role).IsRequired();
    });
}
    }
}
