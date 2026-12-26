using System.ComponentModel.DataAnnotations;
using Ghips.Autotriaje.Api.Errores;
using Ghips.Autotriaje.Api.Seguridad;
using Ghips.Autotriaje.Application.Acceso;
using Ghips.Autotriaje.Domain.Acceso;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/sesion")]
public sealed class SesionController(ServicioAcceso acceso, IRepositorioUsuarios usuarios) : ControllerBase
{
    /// <summary>Inicia sesión.</summary>
    /// <remarks>El navegador guarda la cookie y la envía en las siguientes solicitudes.</remarks>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType<SesionActual>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SesionActual>> Iniciar(DatosInicioSesion datos, CancellationToken cancelacion)
    {
        var resultado = await acceso.IniciarSesionAsync(datos.NombreUsuario!, datos.Clave!, cancelacion);
        if (!resultado.EsExitoso)
        {
            return this.AProblema(resultado.Error);
        }

        await HttpContext.IniciarSesionAsync(resultado.Valor);
        return SesionActual.De(resultado.Valor);
    }

    /// <summary>Indica quién tiene la sesión abierta.</summary>
    [HttpGet]
    [ProducesResponseType<SesionActual>(StatusCodes.Status200OK)]
    public async Task<ActionResult<SesionActual>> Consultar(CancellationToken cancelacion)
    {
        var usuario = await usuarios.BuscarActivoAsync(User.IdUsuario(), cancelacion);
        return usuario is null ? Unauthorized() : SesionActual.De(usuario);
    }

    /// <summary>Cierra la sesión en este equipo.</summary>
    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cerrar()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    /// <summary>Cambia la contraseña propia y cierra las sesiones abiertas en otros equipos.</summary>
    [HttpPut("clave")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CambiarClave(DatosCambioClave datos, CancellationToken cancelacion)
    {
        var resultado = await acceso.CambiarClavePropiaAsync(
            User.IdUsuario(), datos.ClaveActual!, datos.ClaveNueva!, cancelacion);
        if (!resultado.EsExitoso)
        {
            return this.AProblema(resultado.Error);
        }

        await HttpContext.IniciarSesionAsync(resultado.Valor);
        return NoContent();
    }
}

public sealed record DatosInicioSesion(
    [Required(ErrorMessage = "Debe ingresar el usuario.")]
    [StringLength(50, ErrorMessage = "El usuario es demasiado largo.")]
    string? NombreUsuario,
    [Required(ErrorMessage = "Debe ingresar la contraseña.")]
    [StringLength(PoliticaClave.LongitudMaxima, ErrorMessage = "La contraseña es demasiado larga.")]
    string? Clave);

public sealed record DatosCambioClave(
    [Required(ErrorMessage = "Debe ingresar la contraseña actual.")]
    [StringLength(PoliticaClave.LongitudMaxima, ErrorMessage = "La contraseña es demasiado larga.")]
    string? ClaveActual,
    [Required(ErrorMessage = "Debe ingresar la contraseña nueva.")]
    string? ClaveNueva);

public sealed record SesionActual(string NombreUsuario, string NombreCompleto, Rol Rol)
{
    internal static SesionActual De(Credencial usuario) =>
        new(usuario.NombreUsuario, usuario.NombreCompleto, usuario.Rol);
}
