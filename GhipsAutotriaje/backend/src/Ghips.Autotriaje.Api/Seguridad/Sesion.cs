using System.Globalization;
using System.Security.Claims;
using Ghips.Autotriaje.Application.Acceso;
using Ghips.Autotriaje.Domain.Acceso;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;

namespace Ghips.Autotriaje.Api.Seguridad;

/// <summary>
/// La sesión viaja en una cookie cifrada que JavaScript no puede leer. En cada solicitud se comprueba en la base
/// que el usuario siga activo, así que desactivarlo o cambiarle la contraseña lo saca de inmediato.
/// </summary>
internal static class Sesion
{
    private const string ClaimSello = "sello";

    // El quiosco no tiene quien inicie sesión cada día: se renueva sola mientras se use.
    private static readonly TimeSpan DuracionQuiosco = TimeSpan.FromDays(30);
    private static readonly TimeSpan DuracionPersonal = TimeSpan.FromHours(12);

    public static IServiceCollection AgregarSesion(this IServiceCollection servicios, IConfiguration configuracion)
    {
        servicios
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(o =>
            {
                o.Cookie.Name = "ghips_sesion";
                o.Cookie.HttpOnly = true;
                o.Cookie.SecurePolicy = CookieSecurePolicy.Always;

                // El navegador no la envía si la solicitud nace en otro sitio.
                o.Cookie.SameSite = SameSiteMode.Strict;

                o.Events.OnValidatePrincipal = ValidarAsync;
                o.Events.OnRedirectToLogin = c => Responder(c.Response, StatusCodes.Status401Unauthorized);
                o.Events.OnRedirectToAccessDenied = c => Responder(c.Response, StatusCodes.Status403Forbidden);
            });
        servicios.AddAuthorization();

        // Claves con que se cifra la cookie. Deben sobrevivir a un reinicio o todos perderían la sesión.
        var proteccion = servicios.AddDataProtection().SetApplicationName("GHIPS.Autotriaje");
        if (configuracion["CarpetaClavesSesion"] is { Length: > 0 } carpeta)
        {
            proteccion.PersistKeysToFileSystem(new DirectoryInfo(carpeta));
        }

        return servicios;
    }

    public static Task IniciarSesionAsync(this HttpContext contexto, Credencial usuario)
    {
        var ahora = contexto.RequestServices.GetRequiredService<TimeProvider>().GetUtcNow();
        var esQuiosco = usuario.Rol == Rol.Quiosco;
        var identidad = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString(CultureInfo.InvariantCulture)),
                new Claim(ClaimTypes.Role, usuario.Rol.ToString()),
                new Claim(ClaimSello, usuario.Sello.ToString()),
            ],
            CookieAuthenticationDefaults.AuthenticationScheme);

        return contexto.SignInAsync(
            new ClaimsPrincipal(identidad),
            new AuthenticationProperties
            {
                IsPersistent = esQuiosco,
                AllowRefresh = esQuiosco,
                ExpiresUtc = ahora + (esQuiosco ? DuracionQuiosco : DuracionPersonal),
            });
    }

    public static int IdUsuario(this ClaimsPrincipal usuario) =>
        int.Parse(usuario.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);

    private static async Task ValidarAsync(CookieValidatePrincipalContext contexto)
    {
        var acceso = contexto.HttpContext.RequestServices.GetRequiredService<ServicioAcceso>();

        if (contexto.Principal is { } usuario
            && Guid.TryParse(usuario.FindFirstValue(ClaimSello), out var sello)
            && await acceso.SesionVigenteAsync(usuario.IdUsuario(), sello, contexto.HttpContext.RequestAborted))
        {
            return;
        }

        contexto.RejectPrincipal();
        await contexto.HttpContext.SignOutAsync();
    }

    private static Task Responder(HttpResponse respuesta, int estado)
    {
        respuesta.StatusCode = estado;
        return Task.CompletedTask;
    }
}
