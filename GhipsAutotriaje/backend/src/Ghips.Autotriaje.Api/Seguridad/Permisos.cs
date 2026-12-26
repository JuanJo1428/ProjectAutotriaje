using Ghips.Autotriaje.Domain.Acceso;

namespace Ghips.Autotriaje.Api.Seguridad;

/// <summary>Qué roles pueden usar cada parte de la API. Se usa en <c>[Authorize(Roles = ...)]</c>.</summary>
internal static class Permisos
{
    public const string RegistrarPacientes = $"{nameof(Rol.Quiosco)},{VerSalaEspera}";
    public const string VerSalaEspera = $"{nameof(Rol.Personal)},{GestionarUsuarios}";
    public const string GestionarUsuarios = nameof(Rol.Administrador);
}
