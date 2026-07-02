using Microsoft.EntityFrameworkCore;
namespace Comercio.Models;

public class DetalleVenta
{
    public int Id { get; set; }

    public int VentaId { get; set; }
    public Venta? Venta { get; set; }

    public int ProductoId { get; set; }
    public Producto? Producto { get; set; }

    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal => Cantidad * PrecioUnitario;

    public static void Configure(ModelBuilder mb)
    {
        mb.Entity<DetalleVenta>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.PrecioUnitario).HasColumnType("decimal(18,2)");
            e.HasOne(x => x.Venta)
                .WithMany(v => v.Detalles)
                .HasForeignKey(x => x.VentaId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Producto)
                .WithMany(p => p.Detalles)
                .HasForeignKey(x => x.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}