using Microsoft.EntityFrameworkCore;
namespace Comercio.Models;

public class Producto
{
    public int Id { get; set; }

    public int CategoriaProductoId { get; set; }
    public CategoriaProducto? Categoria { get; set; }

    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string? Codigo { get; set; }

    public decimal Precio { get; set; }
    public int Stock { get; set; }

    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();

    public static void Configure(ModelBuilder mb)
    {
        mb.Entity<Producto>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).IsRequired().HasMaxLength(150);
            e.Property(x => x.Descripcion).HasMaxLength(500);
            e.Property(x => x.Codigo).HasMaxLength(50);
            e.Property(x => x.Precio).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(x => x.CategoriaProductoId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.Codigo).IsUnique();
        });
    }
}