using Ghips.Autotriaje.Domain.Acceso;

namespace Ghips.Autotriaje.Application.Acceso;

public interface IRepositorioUsuarios
{
    /// <summary>
    /// Cuenta el intento de acceso y devuelve al usuario. Se cuenta antes de revisar la contraseña para que
    /// muchos intentos simultáneos no puedan superar el límite.
    /// </summary>
    /// <returns><c>null</c> si no existe, está inactivo o está bloqueado.</returns>
    Task<Credencial?> IniciarIntentoAsync(
        string nombreUsuario, DateTime fechaUtc, int maximoIntentos, int minutosBloqueo, CancellationToken cancelacion);

    /// <summary>Deja en cero los intentos fallidos y anota la fecha del acceso.</summary>
    Task RegistrarAccesoAsync(int idUsuario, DateTime fechaUtc, CancellationToken cancelacion);

    /// <returns><c>null</c> si no existe o está inactivo.</returns>
    Task<Credencial?> BuscarActivoAsync(int idUsuario, CancellationToken cancelacion);

    Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken cancelacion);

    /// <returns><c>null</c> si el nombre de usuario ya existe.</returns>
    Task<int?> CrearAsync(
        string nombreUsuario, string nombreCompleto, string claveHash, Rol rol, DateTime fechaUtc, CancellationToken cancelacion);

    Task<ResultadoActualizacion> ActualizarAsync(
        int idUsuario, string nombreCompleto, Rol rol, bool activo, CancellationToken cancelacion);

    /// <summary>Cambia la contraseña, desbloquea al usuario y cierra todas sus sesiones.</summary>
    Task CambiarClaveAsync(int idUsuario, string claveHash, CancellationToken cancelacion);
}

public enum ResultadoActualizacion
{
    Actualizado = 1,
    NoExiste = 2,
    UltimoAdministrador = 3,
}

/// <param name="Sello">Cambia con la contraseña, el rol o el estado. Una sesión con otro sello deja de servir.</param>
public sealed record Credencial(
    int IdUsuario, string NombreUsuario, string NombreCompleto, string ClaveHash, Rol Rol, Guid Sello);

public sealed record Usuario(
    int IdUsuario, string NombreUsuario, string NombreCompleto, Rol Rol, bool Activo, bool Bloqueado, DateTime? UltimoAccesoUtc);
