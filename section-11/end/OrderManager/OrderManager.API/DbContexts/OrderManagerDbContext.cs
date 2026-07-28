using Microsoft.EntityFrameworkCore;
using OrderManager.API.Entities;

namespace OrderManager.API.DbContexts;

public class OrderManagerDbContext(DbContextOptions<OrderManagerDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderLine> OrderLines { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ShipmentTracking> ShipmentTracking { get; set; }
    public DbSet<Vendor> Vendors { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>()
            .ToTable("Customers")
            .Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(150);

        modelBuilder.Entity<Customer>()
            .Property(c => c.Email)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<Customer>()
            .Property(c => c.ShippingAddress)
            .HasMaxLength(300);

        modelBuilder.Entity<Order>()
            .ToTable("Orders")
            .Property(o => o.Title)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Order>()
            .Property(o => o.Description)
            .HasMaxLength(300);

        modelBuilder.Entity<Order>()
            .Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        modelBuilder.Entity<OrderLine>()
            .ToTable("OrderLines")
            .Property(ol => ol.Details)
            .HasMaxLength(300);

        modelBuilder.Entity<Product>()
            .ToTable("Products")
            .Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Product>()
            .Property(p => p.Description)
            .HasMaxLength(300);

        modelBuilder.Entity<Vendor>()
            .ToTable("Vendors")
            .Property(v => v.Name)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<Vendor>()
            .Property(v => v.Address)
            .HasMaxLength(200);

        modelBuilder.Entity<Vendor>()
            .Property(v => v.Email)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<ShipmentTracking>()
            .ToTable("ShipmentTracking")
            .Property(st => st.Carrier)
            .IsRequired();

        modelBuilder.Entity<ShipmentTracking>()
            .Property(st => st.TrackingNumber)
            .IsRequired();

        modelBuilder.Entity<ShipmentTracking>()
            .Property(st => st.Status)
            .IsRequired();

        OrderManagerDbContextSeed.Seed(modelBuilder);
    }
}
