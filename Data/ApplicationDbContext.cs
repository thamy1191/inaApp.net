using inaApp.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
namespace inaApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Producto> Producto { get; set; }
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<CategoriaProducto> CategoriaProducto { get; set; }
        public DbSet<Factura> Factura { get; set; }
        public DbSet<FacturaDetalle> FacturaDetalle { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //relacion producto categoria
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.CategoriaProducto)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            //relacion cliente - factura
            modelBuilder.Entity<Factura>()
                .HasOne(f => f.Cliente)
                .WithMany()
                .HasForeignKey(f => f.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            //relacion factura - facturadetalle
            modelBuilder.Entity<Factura>()
                .HasMany(f => f.Detalles)
                .WithOne(d => d.Factura)
                .HasForeignKey(d => d.FacturaId)
                .OnDelete(DeleteBehavior.Cascade);

            //relacion producto - facturadetalle
            modelBuilder.Entity<FacturaDetalle>()
                .HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            //precision decimales factura
            modelBuilder.Entity<Factura>().Property(f => f.Subtotal).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Factura>().Property(f => f.Impuesto).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Factura>().Property(f => f.Descuento).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<Factura>().Property(f => f.Total).HasColumnType("decimal(18,2)");

            //precision decimales facturadetalle
            modelBuilder.Entity<FacturaDetalle>().Property(d => d.PrecioUnitario).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<FacturaDetalle>().Property(d => d.Subtotal).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<FacturaDetalle>().Property(d => d.Impuesto).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<FacturaDetalle>().Property(d => d.TotalLinea).HasColumnType("decimal(18,2)");

            //relacio cliente con tipo de cliente
            base.OnModelCreating(modelBuilder);
        }
    }
}