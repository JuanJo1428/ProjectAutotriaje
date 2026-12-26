using Dapper;
using Ghips.Autotriaje.Application.SalaEspera;
using Ghips.Autotriaje.Infrastructure.BaseDatos;

namespace Ghips.Autotriaje.Infrastructure.Repositorios;

internal sealed class RepositorioSalaEspera(Procedimientos bd) : IRepositorioSalaEspera
{
    public async Task<IReadOnlyList<FilaSalaEspera>> ListarAsync(CancellationToken cancelacion)
    {
        var filas = await bd.ListarAsync<Fila>("usp_SalaEspera_Listar", null, cancelacion);

        return
        [
            .. filas.Select(f => new FilaSalaEspera(
                f.IdAtencion, f.FechaRegistro, f.EdadPaciente, f.CondicionMaternidad, f.CondicionMental,
                f.CondicionOncologica, AutotriajeTerminado: f.AutotriajeIniciado, f.NivelPrioridad, f.PrimerNombre,
                f.SegundoNombre, f.PrimerApellido, f.SegundoApellido, f.TipoDocumento, f.NroDocumento)),
        ];
    }

    public Task<FilaDetalleAtencion?> BuscarDetalleAsync(int idAtencion, CancellationToken cancelacion) =>
        bd.LeerVariosAsync(
            "usp_Atencion_ObtenerDetalle",
            new { IdAtencion = idAtencion },
            async resultados =>
            {
                var atencion = await resultados.ReadSingleOrDefaultAsync<FilaDetalle>();
                var respuestas = await resultados.ReadAsync<RespuestaPretriaje>();

                return atencion is null
                    ? null
                    : new FilaDetalleAtencion(
                        atencion.IdAtencion,
                        atencion.FechaRegistro,
                        atencion.MotivoConsulta,
                        atencion.FlujoClinico,
                        respuestas.AsList());
            },
            cancelacion);

    private sealed record FilaDetalle(int IdAtencion, DateTime FechaRegistro, string? MotivoConsulta, string? FlujoClinico);

    private sealed record Fila(
        int IdAtencion,
        DateTime FechaRegistro,
        int EdadPaciente,
        bool CondicionMaternidad,
        bool CondicionMental,
        bool CondicionOncologica,
        bool AutotriajeIniciado,
        int? NivelPrioridad,
        string PrimerNombre,
        string? SegundoNombre,
        string PrimerApellido,
        string? SegundoApellido,
        string TipoDocumento,
        string NroDocumento);
}
