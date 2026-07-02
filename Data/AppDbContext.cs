using Comercio.Models;
using Microsoft.EntityFrameworkCore;

namespace Comercio.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<CategoriaProducto> CategoriasProducto => Set<CategoriaProducto>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetalleVentas => Set<DetalleVenta>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        CategoriaProducto.Configure(modelBuilder);
        Producto.Configure(modelBuilder);
        Usuario.Configure(modelBuilder);
        Cliente.Configure(modelBuilder);
        Venta.Configure(modelBuilder);
        DetalleVenta.Configure(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }
}