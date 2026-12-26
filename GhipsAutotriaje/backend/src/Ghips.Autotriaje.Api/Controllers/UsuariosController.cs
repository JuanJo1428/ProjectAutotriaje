using System.ComponentModel.DataAnnotations;
using Ghips.Autotriaje.Api.Errores;
using Ghips.Autotriaje.Api.Seguridad;
using Ghips.Autotriaje.Application.Acceso;
using Ghips.Autotriaje.Domain.Acceso;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Api.Controllers;

/// <summary>Usuarios del sistema. Solo para administradores.</summary>
[ApiController]
[Authorize(Roles = Permisos.GestionarUsuarios)]
[Route("api/v1/usuarios")]
public sealed class UsuariosController(ServicioUsuarios usuarios) : ControllerBase
{
    /// <summary>Lista todos los usuarios, activos e inactivos.</summary>
    [HttpGet]
    public Task<IReadOnlyList<Usuario>> Listar(CancellationToken cancelacion) => usuarios.ListarAsync(cancelacion);

    /// <summary>Crea un usuario.</summary>
    /// <remarks>Roles: Quiosco, Personal o Administrador.</remarks>
    [HttpPost]
    [ProducesResponseType<Usuario>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Usuario>> Crear(DatosNuevoUsuario datos, CancellationToken cancelacion) =>
        this.ARespuesta(await usuarios.CrearAsync(
            datos.NombreUsuario!, datos.NombreCompleto!, datos.Clave!, datos.Rol!.Value, cancelacion));

    /// <summary>Cambia el nombre, el rol o el estado.</summary>
    /// <remarks>Al desactivarlo o cambiarle el rol se cierran sus sesiones.</remarks>
    [HttpPut("{idUsuario:int}")]
    [ProducesResponseType<Usuario>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<Usuario>> Actualizar(
        int idUsuario, DatosUsuario datos, CancellationToken cancelacion) =>
        this.ARespuesta(await usuarios.ActualizarAsync(
            idUsuario, datos.NombreCompleto!, datos.Rol!.Value, datos.Activo!.Value, cancelacion));

    /// <summary>Asigna una contraseña nueva a quien la olvidó.</summary>
    /// <remarks>También lo desbloquea y cierra sus sesiones.</remarks>
    [HttpPut("{idUsuario:int}/clave")]
    [ProducesResponseType<Usuario>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Usuario>> RestablecerClave(
        int idUsuario, DatosClaveNueva datos, CancellationToken cancelacion) =>
        this.ARespuesta(await usuarios.RestablecerClaveAsync(idUsuario, datos.Clave!, cancelacion));
}

public sealed record DatosNuevoUsuario(
    [Required(ErrorMessage = "Debe ingresar el usuario.")]
    [StringLength(50, ErrorMessage = "El usuario admite máximo 50 caracteres.")]
    string? NombreUsuario,
    [Required(ErrorMessage = "Debe ingresar el nombre completo.")]
    [StringLength(100, ErrorMessage = "El nombre admite máximo 100 caracteres.")]
    string? NombreCompleto,
    [Required(ErrorMessage = "Debe ingresar la contraseña.")]
    string? Clave,
    [Required(ErrorMessage = "Debe indicar el rol.")]
    Rol? Rol);

public sealed record DatosUsuario(
    [Required(ErrorMessage = "Debe ingresar el nombre completo.")]
    [StringLength(100, ErrorMessage = "El nombre admite máximo 100 caracteres.")]
    string? NombreCompleto,
    [Required(ErrorMessage = "Debe indicar el rol.")]
    Rol? Rol,
    [Required(ErrorMessage = "Debe indicar si está activo.")]
    bool? Activo);

public sealed record DatosClaveNueva(
    [Required(ErrorMessage = "Debe ingresar la contraseña.")]
    string? Clave);
