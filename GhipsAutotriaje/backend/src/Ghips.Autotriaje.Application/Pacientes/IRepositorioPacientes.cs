using Ghips.Autotriaje.Domain.Pacientes;

namespace Ghips.Autotriaje.Application.Pacientes;

public interface IRepositorioPacientes
{
    Task<Paciente?> BuscarPorDocumentoAsync(int idTipoDocumento, string nroDocumento, CancellationToken cancelacion);

    Task<Paciente?> BuscarPorIdAsync(int idPaciente, CancellationToken cancelacion);

    /// <summary>Crea al paciente, o actualiza sus datos si cambiaron. Si estaba inactivo, lo reactiva.</summary>
    Task<(AccionPaciente Accion, bool Reactivado, Paciente Paciente)> GuardarAsync(
        DatosPaciente datos, DateTime fechaUtc, CancellationToken cancelacion);
}

public enum AccionPaciente
{
    Creado = 1,
    Actualizado = 2,
    SinCambios = 3,
}

public sealed record Paciente(
    int IdPaciente,
    int IdTipoDocumento,
    string TipoDocumento,
    string NroDocumento,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    int IdGenero,
    string Genero,
    DateOnly FechaNacimiento);
