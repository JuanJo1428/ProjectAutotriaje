using Ghips.Autotriaje.Application.Comun;
using Ghips.Autotriaje.Domain.Acceso;
using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Application.Acceso;

/// <summary>Inicio de sesión y contraseña propia.</summary>
public sealed class ServicioAcceso(IRepositorioUsuarios usuarios, IProtectorClaves protector, Reloj reloj)
{
    public const int MaximoIntentos = 5;
    public const int MinutosBloqueo = 15;

    private static string? _hashFicticio;

    public async Task<Resultado<Credencial>> IniciarSesionAsync(
        string nombreUsuario, string clave, CancellationToken cancelacion)
    {
        var usuario = await usuarios.IniciarIntentoAsync(
            nombreUsuario.Trim(), reloj.AhoraUtc, MaximoIntentos, MinutosBloqueo, cancelacion);

        if (usuario is null)
        {
            // Mismo trabajo que con un usuario real: el tiempo de respuesta no revela si existe.
            protector.Coincide(_hashFicticio ??= protector.Proteger("clave ficticia"), clave);
            return ErroresAcceso.CredencialesInvalidas;
        }

        if (!protector.Coincide(usuario.ClaveHash, clave))
        {
            return ErroresAcceso.CredencialesInvalidas;
        }

        await usuarios.RegistrarAccesoAsync(usuario.IdUsuario, reloj.AhoraUtc, cancelacion);
        return usuario;
    }

    /// <summary>Comprueba en cada solicitud que la sesión siga siendo válida.</summary>
    public async Task<bool> SesionVigenteAsync(int idUsuario, Guid sello, CancellationToken cancelacion) =>
        await usuarios.BuscarActivoAsync(idUsuario, cancelacion) is { } usuario && usuario.Sello == sello;

    public async Task<Resultado<Credencial>> CambiarClavePropiaAsync(
        int idUsuario, string claveActual, string claveNueva, CancellationToken cancelacion)
    {
        var usuario = await usuarios.BuscarActivoAsync(idUsuario, cancelacion);
        if (usuario is null)
        {
            return ErroresAcceso.UsuarioNoExiste;
        }

        if (!protector.Coincide(usuario.ClaveHash, claveActual))
        {
            return ErroresAcceso.ClaveActualIncorrecta;
        }

        if (PoliticaClave.Revisar(claveNueva, usuario.NombreUsuario) is { } error)
        {
            return error;
        }

        await usuarios.CambiarClaveAsync(idUsuario, protector.Proteger(claveNueva), cancelacion);

        return await usuarios.BuscarActivoAsync(idUsuario, cancelacion) is { } actualizado
            ? actualizado
            : ErroresAcceso.UsuarioNoExiste;
    }
}
