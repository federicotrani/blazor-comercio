using Microsoft.EntityFrameworkCore;
namespace Comercio.Models;

public class Venta
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;

    public string Numero { get; set; } = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();

    public int? ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public decimal Total { get; set; }

    public string Estado { get; set; } = "Pagada";

    public string? Observaciones { get; set; }

    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();

    public static void Configure(ModelBuilder mb)
    {
        mb.Entity<Venta>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Numero).IsRequired().HasMaxLength(20);
            e.Property(x => x.Total).HasColumnType("decimal(18,2)");
            e.Property(x => x.Estado).IsRequired().HasMaxLength(30);
            e.Property(x => x.Observaciones).HasMaxLength(500);
            e.HasOne(x => x.Cliente)
                .WithMany(c => c.Ventas)
                .HasForeignKey(x => x.ClienteId)
                .OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Usuario)
                .WithMany(u => u.Ventas)
                .HasForeignKey(x => x.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.Numero).IsUnique();
        });
    }
}