using StroyMaterials.Models;
using Microsoft.EntityFrameworkCore;

namespace StroyMaterials.Data;

public class StroyMaterialsContext : DbContext
{
    // Если у вас другое имя сервера - поменяйте здесь (например .\SQLEXPRESS)
    private const string ConnectionString =
        "Server=localhost;Database=StroyMaterials;Trusted_Connection=True;TrustServerCertificate=True;";

    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Manufacturer> Manufacturers { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Unit> Units { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<PickupPoint> PickupPoints { get; set; }
    public DbSet<OrderStatus> OrderStatuses { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(ConnectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderItem>().HasKey(i => new { i.OrderId, i.ProductId });

        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(10, 2);
        modelBuilder.Entity<Product>().Property(p => p.Discount).HasPrecision(5, 2);

        modelBuilder.Entity<Order>().Property(o => o.OrderDate).HasColumnType("date");
        modelBuilder.Entity<Order>().Property(o => o.DeliveryDate).HasColumnType("date");
    }
}
