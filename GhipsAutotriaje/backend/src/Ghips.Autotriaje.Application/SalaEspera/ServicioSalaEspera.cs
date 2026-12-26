using Ghips.Autotriaje.Application.Comun;
using Ghips.Autotriaje.Domain.Atenciones;
using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Application.SalaEspera;

/// <param name="IdAtencion">Identificador de la atención.</param>
/// <param name="NombreCompleto">Nombres y apellidos.</param>
/// <param name="TipoDocumento">Sigla, por ejemplo CC.</param>
/// <param name="NroDocumento">Número de documento.</param>
/// <param name="Edad">Edad al momento de llegar.</param>
/// <param name="FechaRegistro">Hora de llegada.</param>
/// <param name="MinutosEspera">Minutos completos desde que llegó.</param>
/// <param name="AutotriajeTerminado">Si completó el cuestionario. Solo entonces tiene detalle para mostrar.</param>
/// <param name="NivelPrioridad">Nivel clínico, de 1 a 5; vacío si no terminó el autotriaje. No altera el orden.</param>
/// <param name="MotivosPriorizacion">Por qué va en el primer grupo; vacío si no pertenece a él.</param>
public sealed record PacienteEnEspera(
    int IdAtencion,
    string NombreCompleto,
    string TipoDocumento,
    string NroDocumento,
    int Edad,
    DateTimeOffset FechaRegistro,
    int MinutosEspera,
    bool AutotriajeTerminado,
    int? NivelPrioridad,
    IReadOnlyList<MotivoPriorizacion> MotivosPriorizacion);

/// <param name="IdAtencion">Identificador de la atención.</param>
/// <param name="MotivoConsulta">Lo que escribió el paciente; vacío si aún no lo indica.</param>
/// <param name="SintomaPredominante">Flujo clínico asignado; vacío si aún no tiene.</param>
/// <param name="MinutosEspera">Minutos completos desde que llegó.</param>
/// <param name="Respuestas">Preguntas y respuestas del cuestionario, en orden.</param>
public sealed record DetalleAtencion(
    int IdAtencion,
    string? MotivoConsulta,
    string? SintomaPredominante,
    int MinutosEspera,
    IReadOnlyList<RespuestaPretriaje> Respuestas);

public sealed class ServicioSalaEspera(IRepositorioSalaEspera sala, Reloj reloj)
{
    public async Task<IReadOnlyList<PacienteEnEspera>> ListarAsync(CancellationToken cancelacion)
    {
        var filas = await sala.ListarAsync(cancelacion);

        return
        [
            .. filas.Select(f => new PacienteEnEspera(
                f.IdAtencion,
                string.Join(' ', new[] { f.PrimerNombre, f.SegundoNombre, f.PrimerApellido, f.SegundoApellido }
                    .Where(parte => !string.IsNullOrWhiteSpace(parte))),
                f.TipoDocumento,
                f.NroDocumento,
                f.EdadPaciente,
                Reloj.EnColombia(f.FechaRegistro),
                MinutosDesde(f.FechaRegistro),
                f.AutotriajeTerminado,
                f.AutotriajeTerminado ? f.NivelPrioridad : null,
                ReglasPriorizacion.Motivos(
                    f.EdadPaciente, f.CondicionMaternidad, f.CondicionMental, f.CondicionOncologica))),
        ];
    }

    public async Task<Resultado<DetalleAtencion>> ConsultarDetalleAsync(int idAtencion, CancellationToken cancelacion)
    {
        var detalle = await sala.BuscarDetalleAsync(idAtencion, cancelacion);
        if (detalle is null)
        {
            return ErroresAtencion.NoExiste;
        }

        return new DetalleAtencion(
            detalle.IdAtencion,
            detalle.MotivoConsulta,
            detalle.FlujoClinico,
            MinutosDesde(detalle.FechaRegistro),
            detalle.Respuestas);
    }

    private int MinutosDesde(DateTime llegada) =>
        Math.Max(0, (int)(reloj.Ahora - Reloj.EnColombia(llegada)).TotalMinutes);
}
