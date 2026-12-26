using Ghips.Autotriaje.Application.Atenciones;
using Ghips.Autotriaje.Infrastructure.BaseDatos;
using Microsoft.Data.SqlClient;

namespace Ghips.Autotriaje.Infrastructure.Repositorios;

internal sealed class RepositorioAtenciones(Procedimientos bd) : IRepositorioAtenciones
{
    public async Task<Atencion?> BuscarPendienteAsync(int idPaciente, CancellationToken cancelacion) =>
        (await bd.BuscarAsync<FilaAtencion>(
            "usp_Atencion_ObtenerPendiente", new { IdPaciente = idPaciente }, cancelacion))?.AAtencion();

    public async Task<(bool Creada, Atencion Atencion)?> CrearAsync(NuevaAtencion atencion, CancellationToken cancelacion)
    {
        try
        {
            return await bd.LeerVariosAsync(
                "usp_Atencion_Crear",
                atencion,
                async resultados =>
                {
                    var creada = await resultados.ReadSingleAsync<bool>();
                    var fila = await resultados.ReadSingleAsync<FilaAtencion>();
                    return (creada, fila.AAtencion());
                },
                cancelacion);
        }
        catch (SqlException ex) when (ex.Number == ErroresProcedimiento.NoExiste)
        {
            return null;
        }
    }

    private sealed record FilaAtencion(
        int IdAtencion,
        int IdPaciente,
        DateTime FechaRegistro,
        int EdadPaciente,
        bool CondicionMaternidad,
        bool CondicionMental,
        bool CondicionOncologica,
        bool AutotriajeIniciado,
        string? MotivoConsulta,
        int? IdPrioridad,
        int? IdFlujoClinico)
    {
        // La columna se llama "iniciado", pero la aplicación anterior la marca al terminar.
        public Atencion AAtencion() => new(
            IdAtencion, EdadPaciente, CondicionMaternidad, CondicionMental, CondicionOncologica, AutotriajeIniciado);
    }
}
