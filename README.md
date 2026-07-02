# Comercio

Sistema de gestión comercial desarrollado como aplicación web **Blazor Server** sobre **.NET 10**. Permite administrar productos, categorías, ventas, clientes y usuarios de un pequeño comercio, con un panel de control (dashboard) que resume métricas clave del negocio.

## Características

- **Dashboard** con indicadores en tiempo real: stock total, cantidad de ventas, total facturado, clientes, productos con bajo stock y últimas ventas.
- **Administración** (solo rol `Administrador`):
  - Productos (código, nombre, precio, stock, categoría).
  - Categorías de productos.
  - Ventas con sus detalles (cliente, usuario, total, estado).
  - Usuarios del sistema.
- **Inventario** y **Reportes**: secciones presentes como marcadores de posición para ampliar funcionalidad.
- **Autenticación por cookies** con dos roles: `Administrador` y `Vendedor`. Acceso denegado redirige a `/access-denied`.
- **Semilla de datos** automática al iniciar (usuarios, categorías, productos, clientes y ventas de ejemplo).

## Tecnología

| Área | Detalle |
|------|---------|
| Framework | Blazor Server con modo de renderizado `InteractiveServer` global |
| Runtime | .NET 10 |
| ORM / Base de datos | Entity Framework Core 10 + SQLite |
| Autenticación | Cookies (no ASP.NET Core Identity) |
| UI | Bootstrap 5.3 (incluido en `wwwroot/lib/bootstrap`) + Bootstrap Icons (CDN) |
| Persistencia | `EnsureCreated` + `DbSeeder.SeedAsync` al arranque (sin migraciones EF) |

## Requisitos

- .NET 10 SDK
- Navegador moderno compatible con WebSockets (Blazor Server)

## Puesta en marcha

```bash
dotnet run
```

La aplicación arranca en **http://localhost:5170** (perfil `http`), con `ASPNETCORE_ENVIRONMENT=Development`.

> Si se ejecuta sin el perfil de lanzamiento, debe definirse `ASPNETCORE_ENVIRONMENT=Development`; de lo contrario `MapStaticAssets` lanza `FileNotFoundException` y todas las páginas devuelven 500.

La base de datos `comercio.db` se crea y siembra automáticamente en el primer arranque. Para regenerar datos de ejemplo, elimina el archivo `comercio.db` (junto con `comercio.db-shm` y `comercio.db-wal`) y reinicia la app.

### Compilación

```bash
dotnet build
```

No existe proyecto de pruebas.

## Usuarios de prueba

| Usuario  | Clave      | Rol            |
|----------|------------|----------------|
| `admin`     | `admin123`     | Administrador  |
| `vendedor`  | `vendedor123`  | Vendedor       |

## Estructura del proyecto

```
Comercio/
├── Program.cs              # DI, auth, endpoints de cuenta, bootstrap de BD
├── Components/
│   ├── App.razor           # Raíz de la app
│   ├── Routes.razor        # AuthorizeRouteView + redirección a login
│   ├── Layout/             # MainLayout, LoginLayout, ReconnectModal
│   └── Pages/
│       ├── Dashboard.razor # / (panel principal)
│       ├── Login.razor     # /login
│       ├── Configuraciones.razor
│       ├── AccessDenied.razor
│       ├── NotFound.razor
│       ├── Administracion/ # Productos, Categorias, Ventas, Usuarios
│       ├── Inventario/     # marcadores de posición
│       └── Reportes/       # marcadores de posición
├── Models/                 # Entidades con Configuración EF (Producto, Venta, etc.)
├── Data/
│   ├── AppDbContext.cs     # DbSets + OnModelCreating
│   └── DbSeeder.cs         # Semilla y hash de claves (SHA256)
├── Services/
│   └── AuthService.cs      # Autenticación de usuarios
└── wwwroot/                # app.css, lib/bootstrap (5.3)
```

## Notas de implementación

- El login (`Login.razor`) usa un `<form method="post">` HTML plano dirigido a `POST /account/login`; **no** debe convertirse a `EditForm` interactivo, porque `HttpContext.SignInAsync` solo funciona en la petición SSR estática.
- Las claves se almacenan como hash SHA256 hexadecimal (`DbSeeder.HashClave`); la verificación se realiza con `DbSeeder.VerificarClave`.
- El navbar está codificado directamente en `MainLayout.razor` (no existe `NavMenu.razor`).
- Para usar extensiones async de EF (`ToListAsync`, `SumAsync`, `Include`) en archivos `.razor`, se requiere `@using Microsoft.EntityFrameworkCore`.
