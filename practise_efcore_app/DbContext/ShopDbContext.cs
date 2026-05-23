using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Shop
{
    public partial class ShopDbContext : DbContext
    {
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<Client> Clients { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-78CREHS\\SQLEXPRESS;Database=ShopDB;Integrated Security=True;TrustServerCertificate=True;");           
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Встановлюємо ставлення "один до багатьох" між замовленнями та продуктами
            modelBuilder.Entity<Order>()
        .HasMany(o => o.Products)
        .WithMany(p => p.Orders)
        .UsingEntity<Dictionary<string, object>>(
            "OrderProducts",
            j => j.HasOne<Product>()
                  .WithMany()
                  .HasForeignKey("ProductId"),
            j => j.HasOne<Order>()
                  .WithMany()
                  .HasForeignKey("OrderId")
        );

            // Встановлюємо зв'язок "один до одного" між замовленнями та клієнтами
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany()
                .HasForeignKey(o => o.ClientId);
        }
    }
}
