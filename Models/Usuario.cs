using Microsoft.EntityFrameworkCore;
namespace Comercio.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public string ClaveHash { get; set; } = string.Empty;
    public string Rol { get; set; } = "Usuario";
    public string? Email { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();

    public static void Configure(ModelBuilder mb)
    {
        mb.Entity<Usuario>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Nombre).IsRequired().HasMaxLength(150);
            e.Property(x => x.NombreUsuario).IsRequired().HasMaxLength(50);
            e.Property(x => x.ClaveHash).IsRequired();
            e.Property(x => x.Rol).IsRequired().HasMaxLength(50);
            e.Property(x => x.Email).HasMaxLength(200);
            e.HasIndex(x => x.NombreUsuario).IsUnique();
        });
    }
}