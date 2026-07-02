using Facturacion.Models;
using Microsoft.EntityFrameworkCore;

namespace Facturacion.Data
{
    public class FacturacionContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetallesFactura { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=BRAYAN\\SQLEXPRESS;Database=Facturacion;Integrated Security=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DetalleFactura>().HasKey(d => d.DetalleId);
            modelBuilder.Entity<Factura>().HasKey(f => f.FacturaId);
            modelBuilder.Entity<Cliente>().HasKey(c => c.ClienteId);
            modelBuilder.Entity<Producto>().HasKey(p => p.ProductoId);
        }
    }
}