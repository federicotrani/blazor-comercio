using Comercio.Data;
using Microsoft.EntityFrameworkCore;

namespace Comercio.Services;

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? ReturnUrl { get; set; }
}

public class AuthService(AppDbContext db)
{
    public async Task<Models.Usuario?> AutenticarAsync(string username, string password)
    {
        var user = await db.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == username && u.Activo);
        if (user is null) return null;
        if (!Data.DbSeeder.VerificarClave(password, user.ClaveHash)) return null;
        return user;
    }
}