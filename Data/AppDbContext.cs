using APITest.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace APITest.Data;

/// <summary>
/// Application data access context.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Orders set.
    /// </summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>
    /// Order items set.
    /// </summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <summary>
    /// Configures entity mappings and constraints.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Enforce unique order code.
        modelBuilder.Entity<Order>()
            .HasIndex(x => x.Code)
            .IsUnique();

        // Make order code required.
        modelBuilder.Entity<Order>()
            .Property(x => x.Code)
            .IsRequired();

        // Make item description required.
        modelBuilder.Entity<OrderItem>()
            .Property(x => x.Description)
            .IsRequired();

        // Set money precision for unit price.
        modelBuilder.Entity<OrderItem>()
            .Property(x => x.UnitPrice)
            .HasPrecision(18, 2);

        // Configure one-to-many relation between order and items.
        modelBuilder.Entity<Order>()
            .HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
