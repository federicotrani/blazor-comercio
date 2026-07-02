# AGENTS.md

Blazor Server app on .NET 10 with global `InteractiveServer` render mode, EF Core + SQLite, cookie auth.

## Commands

- Run (dev): `dotnet run` → http://localhost:5170 (launch profile sets `ASPNETCORE_ENVIRONMENT=Development`).
- Run without launch profile: must pass `ASPNETCORE_ENVIRONMENT=Development` yourself, otherwise `MapStaticAssets` throws `FileNotFoundException` for `_framework/blazor.web.js` / `Comercio.styles.css` and every page 500s.
- Build: `dotnet build`. No test project exists.
- Apply DB schema/seed: happens automatically on startup via `EnsureCreated` + `DbSeeder.SeedAsync` in `Program.cs`. Delete `comercio.db` to reseed. There are no EF migrations.

## Auth

- Cookie auth, not ASP.NET Core Identity. Login/logout are minimal-API endpoints `POST /account/login`, `POST /account/logout` (form-encoded).
- `Login.razor` uses `LoginLayout` and a plain HTML `<form method="post">`; do not convert it to an interactive `EditForm` — `HttpContext.SignInAsync` only works in the static SSR request.
- Roles come from `Usuario.Rol` (seeded: `admin/admin123` = `Administrador`, `vendedor/vendedor123` = `Vendedor`). Admin-only pages use `[Authorize(Roles = "Administrador")]`; failed authorization redirects to `/access-denied`.
- Passwords are SHA256-hex (`DbSeeder.HashClave`); verify with `DbSeeder.VerificarClave`.

## Architecture quirks

- `Routes.razor` wraps pages in `AuthorizeRouteView`; unauthenticated users hit `RedirectToLogin.razor` (force-loads `/login`). `MainLayout.razor` assumes the user is already authorized (it's only reached for authorized routes).
- The navbar lives entirely in `Components/Layout/MainLayout.razor` — there is no `NavMenu.razor` (deleted). Menu routes are hardcoded.
- `_Imports.razor` must keep `@using static Microsoft.AspNetCore.Components.Web.RenderMode` — without it, `@rendermode="InteractiveServer"` in `App.razor` won't compile.
- EF async extensions (`ToListAsync`, `SumAsync`, `Include`) require `@using Microsoft.EntityFrameworkCore` in `.razor` files; missing it produces misleading "method not found" errors.
- Bootstrap 5.3 is vendored under `wwwroot/lib/bootstrap`; Bootstrap Icons is loaded from CDN in `App.razor`. Theme color is `--azul-oscuro: #14274e` in `wwwroot/app.css`.

## Layout

- `Program.cs` — all DI, auth, endpoints, DB bootstrap.
- `Models/` — entities with `static Configure(ModelBuilder)`.
- `Data/` — `AppDbContext`, `DbSeeder`.
- `Services/` — `AuthService` (user lookup).
- `Components/Pages/` — `Dashboard.razor` (`/`), `Login.razor`, plus `Administracion/`, `Inventario/`, `Reportes/` placeholders (Item1/Item2).
