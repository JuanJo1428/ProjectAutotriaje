namespace Ghips.Autotriaje.Application.SalaEspera;

public interface IRepositorioSalaEspera
{
    /// <summary>Pacientes en espera, en el orden en que deben mostrarse.</summary>
    Task<IReadOnlyList<FilaSalaEspera>> ListarAsync(CancellationToken cancelacion);

    Task<FilaDetalleAtencion?> BuscarDetalleAsync(int idAtencion, CancellationToken cancelacion);
}

public sealed record FilaSalaEspera(
    int IdAtencion,
    DateTime FechaRegistro,
    int EdadPaciente,
    bool CondicionMaternidad,
    bool CondicionMental,
    bool CondicionOncologica,
    bool AutotriajeTerminado,
    int? NivelPrioridad,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string TipoDocumento,
    string NroDocumento);

public sealed record FilaDetalleAtencion(
    int IdAtencion,
    DateTime FechaRegistro,
    string? MotivoConsulta,
    string? FlujoClinico,
    IReadOnlyList<RespuestaPretriaje> Respuestas);

public sealed record RespuestaPretriaje(string Pregunta, string Respuesta);
