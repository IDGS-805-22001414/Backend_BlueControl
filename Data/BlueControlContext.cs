using Microsoft.EntityFrameworkCore;
using BlueControlAPI.Models;

namespace BlueControlAPI.Data
{
    public class BlueControlContext : DbContext
    {
        public BlueControlContext(DbContextOptions<BlueControlContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<MateriaPrima> MateriasPrimas { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Cotizacion> Cotizaciones { get; set; }
        public DbSet<RecetaProducto> RecetasProductos { get; set; }
        public DbSet<SolicitudRegistro> SolicitudesRegistro { get; set; }
        public DbSet<ComprasProveedor> ComprasProveedores { get; set; }
        public DbSet<DetalleCompraProveedor> DetallesComprasProveedores { get; set; }
        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }
        public DbSet<ComprasCliente> ComprasClientes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación: CompraProveedor → DetallesCompraProveedor
            modelBuilder.Entity<ComprasProveedor>()
                .HasMany(c => c.Detalles)
                .WithOne(d => d.CompraProveedor)
                .HasForeignKey(d => d.IdCompraProveedor)
                .OnDelete(DeleteBehavior.Cascade); // Si eliminas una compra, se eliminan sus detalles

            // Relación: DetalleCompraProveedor → MateriaPrima
            modelBuilder.Entity<DetalleCompraProveedor>()
                .HasOne(d => d.MateriaPrima)
                .WithMany()
                .HasForeignKey(d => d.IdMateriaPrima)
                .OnDelete(DeleteBehavior.Restrict); // No elimina materia prima si se borra un detalle

            // Relación: RecetaProducto → Producto
            modelBuilder.Entity<RecetaProducto>()
                .HasOne(r => r.Producto)
                .WithMany()
                .HasForeignKey(r => r.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación: RecetaProducto → MateriaPrima
            modelBuilder.Entity<RecetaProducto>()
                .HasOne(r => r.MateriaPrima)
                .WithMany()
                .HasForeignKey(r => r.IdMateriaPrima)
                .OnDelete(DeleteBehavior.Restrict);

            // Administrador prioritario
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    IdUsuario = 1,
                    NombreUsuario = "alondramartinezgore@gmail.com",
                    Contrasena = "AlondTokis905",
                    Rol = "Administrador",
                    IsActive = true
                }
            );
        }
    }
}
