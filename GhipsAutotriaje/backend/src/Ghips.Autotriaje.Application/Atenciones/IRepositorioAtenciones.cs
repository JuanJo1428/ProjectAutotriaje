namespace Ghips.Autotriaje.Application.Atenciones;

public interface IRepositorioAtenciones
{
    Task<Atencion?> BuscarPendienteAsync(int idPaciente, CancellationToken cancelacion);

    /// <summary>Registra la llegada. Si el paciente ya tiene una atención abierta, devuelve esa sin crear otra.</summary>
    /// <returns><c>null</c> si el paciente no existe.</returns>
    Task<(bool Creada, Atencion Atencion)?> CrearAsync(NuevaAtencion atencion, CancellationToken cancelacion);
}

public sealed record NuevaAtencion(
    int IdPaciente,
    DateTime FechaRegistro,
    int EdadPaciente,
    bool CondicionMaternidad,
    bool CondicionMental,
    bool CondicionOncologica);

public sealed record Atencion(
    int IdAtencion,
    int EdadPaciente,
    bool CondicionMaternidad,
    bool CondicionMental,
    bool CondicionOncologica,
    bool AutotriajeTerminado);
