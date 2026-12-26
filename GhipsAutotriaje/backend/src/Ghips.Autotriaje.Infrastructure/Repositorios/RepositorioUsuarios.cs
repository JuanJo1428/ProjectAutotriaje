using Ghips.Autotriaje.Application.Acceso;
using Ghips.Autotriaje.Domain.Acceso;
using Ghips.Autotriaje.Infrastructure.BaseDatos;

namespace Ghips.Autotriaje.Infrastructure.Repositorios;

internal sealed class RepositorioUsuarios(Procedimientos bd, TimeProvider tiempo) : IRepositorioUsuarios
{
    public async Task<Credencial?> IniciarIntentoAsync(
        string nombreUsuario, DateTime fechaUtc, int maximoIntentos, int minutosBloqueo, CancellationToken cancelacion) =>
        (await bd.BuscarAsync<FilaCredencial>(
            "usp_Usuario_IniciarIntento",
            new
            {
                NombreUsuario = nombreUsuario,
                FechaUtc = fechaUtc,
                MaximoIntentos = maximoIntentos,
                MinutosBloqueo = minutosBloqueo,
            },
            cancelacion))?.ACredencial();

    public Task RegistrarAccesoAsync(int idUsuario, DateTime fechaUtc, CancellationToken cancelacion) =>
        bd.EjecutarAsync("usp_Usuario_RegistrarAcceso", new { IdUsuario = idUsuario, FechaUtc = fechaUtc }, cancelacion);

    public async Task<Credencial?> BuscarActivoAsync(int idUsuario, CancellationToken cancelacion) =>
        (await bd.BuscarAsync<FilaCredencial>(
            "usp_Usuario_ObtenerActivo", new { IdUsuario = idUsuario }, cancelacion))?.ACredencial();

    public async Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken cancelacion)
    {
        var filas = await bd.ListarAsync<FilaUsuario>(
            "usp_Usuario_Listar", new { FechaUtc = tiempo.GetUtcNow().UtcDateTime }, cancelacion);

        return
        [
            .. filas.Select(f => new Usuario(
                f.IdUsuario,
                f.NombreUsuario,
                f.NombreCompleto,
                Enum.Parse<Rol>(f.Rol),
                f.Activo,
                f.Bloqueado,
                f.UltimoAccesoUtc is { } fecha ? DateTime.SpecifyKind(fecha, DateTimeKind.Utc) : null)),
        ];
    }

    public Task<int?> CrearAsync(
        string nombreUsuario, string nombreCompleto, string claveHash, Rol rol, DateTime fechaUtc, CancellationToken cancelacion) =>
        bd.BuscarAsync<int?>(
            "usp_Usuario_Crear",
            new
            {
                NombreUsuario = nombreUsuario,
                NombreCompleto = nombreCompleto,
                ClaveHash = claveHash,
                Rol = rol.ToString(),
                FechaUtc = fechaUtc,
            },
            cancelacion);

    public async Task<ResultadoActualizacion> ActualizarAsync(
        int idUsuario, string nombreCompleto, Rol rol, bool activo, CancellationToken cancelacion)
    {
        var resultado = await bd.BuscarAsync<string>(
            "usp_Usuario_Actualizar",
            new { IdUsuario = idUsuario, NombreCompleto = nombreCompleto, Rol = rol.ToString(), Activo = activo },
            cancelacion);

        return Enum.Parse<ResultadoActualizacion>(resultado!);
    }

    public Task CambiarClaveAsync(int idUsuario, string claveHash, CancellationToken cancelacion) =>
        bd.EjecutarAsync("usp_Usuario_CambiarClave", new { IdUsuario = idUsuario, ClaveHash = claveHash }, cancelacion);

    private sealed record FilaCredencial(
        int IdUsuario, string NombreUsuario, string NombreCompleto, string ClaveHash, string Rol, Guid Sello)
    {
        public Credencial ACredencial() =>
            new(IdUsuario, NombreUsuario, NombreCompleto, ClaveHash, Enum.Parse<Rol>(Rol), Sello);
    }

    private sealed record FilaUsuario(
        int IdUsuario, string NombreUsuario, string NombreCompleto, string Rol, bool Activo, bool Bloqueado, DateTime? UltimoAccesoUtc);
}
