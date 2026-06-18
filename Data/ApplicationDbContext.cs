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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //relacion producto categoria
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.CategoriaProducto)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            //relacio cliente con tipo de cliente
            base.OnModelCreating(modelBuilder);
        }

    }
}