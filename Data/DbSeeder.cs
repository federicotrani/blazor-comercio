using Comercio.Models;
using Microsoft.EntityFrameworkCore;

namespace Comercio.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Usuarios.AnyAsync()) return;

        var admin = new Usuario
        {
            Nombre = "Administrador",
            NombreUsuario = "admin",
            Email = "admin@comercio.local",
            Rol = "Administrador",
            ClaveHash = HashClave("admin123"),
            Activo = true
        };
        var vendedor = new Usuario
        {
            Nombre = "Vendedor Demo",
            NombreUsuario = "vendedor",
            Email = "vendedor@comercio.local",
            Rol = "Vendedor",
            ClaveHash = HashClave("vendedor123"),
            Activo = true
        };
        db.Usuarios.AddRange(admin, vendedor);

        var catBebidas = new CategoriaProducto { Nombre = "Bebidas", Descripcion = "Bebidas generales" };
        var catAlimentos = new CategoriaProducto { Nombre = "Alimentos", Descripcion = "Alimentos no perecederos" };
        var catLimpieza = new CategoriaProducto { Nombre = "Limpieza", Descripcion = "Artículos de limpieza" };
        db.CategoriasProducto.AddRange(catBebidas, catAlimentos, catLimpieza);
        await db.SaveChangesAsync();

        var productos = new[]
        {
            new Producto { CategoriaProductoId = catBebidas.Id, Codigo = "B-001", Nombre = "Agua mineral 1.5L", Precio = 1.2m, Stock = 120, Descripcion = "Botella de agua sin gas" },
            new Producto { CategoriaProductoId = catBebidas.Id, Codigo = "B-002", Nombre = "Gaseosa cola 2L", Precio = 2.5m, Stock = 80 },
            new Producto { CategoriaProductoId = catAlimentos.Id, Codigo = "A-001", Nombre = "Arroz 1kg", Precio = 1.8m, Stock = 200 },
            new Producto { CategoriaProductoId = catAlimentos.Id, Codigo = "A-002", Nombre = "Fideos 500g", Precio = 1.1m, Stock = 150 },
            new Producto { CategoriaProductoId = catAlimentos.Id, Codigo = "A-003", Nombre = "Aceite 1L", Precio = 3.4m, Stock = 60 },
            new Producto { CategoriaProductoId = catLimpieza.Id, Codigo = "L-001", Nombre = "Jabón líquido", Precio = 2.9m, Stock = 40 },
            new Producto { CategoriaProductoId = catLimpieza.Id, Codigo = "L-002", Nombre = "Lavandina 1L", Precio = 1.5m, Stock = 5, Descripcion = "Stock bajo" },
        };
        db.Productos.AddRange(productos);
        await db.SaveChangesAsync();

        var cliente = new Cliente { Nombre = "Juan", Apellido = "Pérez", Documento = "12345678", Telefono = "+5491100000000", Email = "juan@example.com" };
        var cliente2 = new Cliente { Nombre = "María", Apellido = "Gómez", Documento = "87654321", Telefono = "+5491111111111" };
        db.Clientes.AddRange(cliente, cliente2);
        await db.SaveChangesAsync();

        var venta = new Venta
        {
            Fecha = DateTime.Now.AddDays(-1),
            ClienteId = cliente.Id,
            UsuarioId = admin.Id,
            Detalles = new List<DetalleVenta>
            {
                new() { ProductoId = productos[0].Id, Cantidad = 2, PrecioUnitario = productos[0].Precio },
                new() { ProductoId = productos[2].Id, Cantidad = 3, PrecioUnitario = productos[2].Precio },
            },
            Estado = "Pagada"
        };
        venta.Total = venta.Detalles.Sum(d => d.Subtotal);
        var venta2 = new Venta
        {
            Fecha = DateTime.Now.AddDays(-2),
            ClienteId = cliente2.Id,
            UsuarioId = vendedor.Id,
            Detalles = new List<DetalleVenta>
            {
                new() { ProductoId = productos[1].Id, Cantidad = 1, PrecioUnitario = productos[1].Precio },
                new() { ProductoId = productos[5].Id, Cantidad = 4, PrecioUnitario = productos[5].Precio },
            },
            Estado = "Pagada"
        };
        venta2.Total = venta2.Detalles.Sum(d => d.Subtotal);
        db.Ventas.AddRange(venta, venta2);
        await db.SaveChangesAsync();
    }

    public static string HashClave(string clave)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(clave);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }

    public static bool VerificarClave(string clave, string hash)
        => HashClave(clave).Equals(hash, StringComparison.OrdinalIgnoreCase);
}