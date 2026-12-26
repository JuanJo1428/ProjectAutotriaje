using Ghips.Autotriaje.Application.Comun;
using Ghips.Autotriaje.Domain.Acceso;
using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Application.Acceso;

/// <summary>Gestión de usuarios por parte de un administrador.</summary>
public sealed class ServicioUsuarios(IRepositorioUsuarios usuarios, IProtectorClaves protector, Reloj reloj)
{
    public Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken cancelacion) => usuarios.ListarAsync(cancelacion);

    public async Task<Resultado<Usuario>> CrearAsync(
        string nombreUsuario, string nombreCompleto, string clave, Rol rol, CancellationToken cancelacion)
    {
        var nombre = nombreUsuario.Trim();

        if (PoliticaClave.Revisar(clave, nombre) is { } error)
        {
            return error;
        }

        var id = await usuarios.CrearAsync(
            nombre, nombreCompleto.Trim(), protector.Proteger(clave), rol, reloj.AhoraUtc, cancelacion);

        return id is null ? ErroresAcceso.UsuarioDuplicado : await BuscarAsync(id.Value, cancelacion);
    }

    public async Task<Resultado<Usuario>> ActualizarAsync(
        int idUsuario, string nombreCompleto, Rol rol, bool activo, CancellationToken cancelacion) =>
        await usuarios.ActualizarAsync(idUsuario, nombreCompleto.Trim(), rol, activo, cancelacion) switch
        {
            ResultadoActualizacion.NoExiste => ErroresAcceso.UsuarioNoExiste,
            ResultadoActualizacion.UltimoAdministrador => ErroresAcceso.UltimoAdministrador,
            _ => await BuscarAsync(idUsuario, cancelacion),
        };

    public async Task<Resultado<Usuario>> RestablecerClaveAsync(
        int idUsuario, string clave, CancellationToken cancelacion)
    {
        var usuario = await BuscarAsync(idUsuario, cancelacion);
        if (!usuario.EsExitoso)
        {
            return usuario;
        }

        if (PoliticaClave.Revisar(clave, usuario.Valor.NombreUsuario) is { } error)
        {
            return error;
        }

        await usuarios.CambiarClaveAsync(idUsuario, protector.Proteger(clave), cancelacion);
        return await BuscarAsync(idUsuario, cancelacion);
    }

    private async Task<Resultado<Usuario>> BuscarAsync(int idUsuario, CancellationToken cancelacion)
    {
        var lista = await usuarios.ListarAsync(cancelacion);

        return lista.FirstOrDefault(u => u.IdUsuario == idUsuario) is { } usuario
            ? usuario
            : ErroresAcceso.UsuarioNoExiste;
    }
}
