using Microsoft.EntityFrameworkCore;
namespace Comercio.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string? Documento { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }

    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();

    public static void Configure(ModelBuilder mb)
    {
        mb.Entity<Cliente>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
            e.Property(x => x.Apellido).IsRequired().HasMaxLength(100);
            e.Property(x => x.Documento).HasMaxLength(30);
            e.Property(x => x.Telefono).HasMaxLength(40);
            e.Property(x => x.Email).HasMaxLength(200);
            e.Property(x => x.Direccion).HasMaxLength(300);
            e.HasIndex(x => x.Documento);
        });
    }
}