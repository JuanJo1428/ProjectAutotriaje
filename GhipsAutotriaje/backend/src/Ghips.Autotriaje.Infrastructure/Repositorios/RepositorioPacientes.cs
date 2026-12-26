using Ghips.Autotriaje.Application.Pacientes;
using Ghips.Autotriaje.Domain.Pacientes;
using Ghips.Autotriaje.Infrastructure.BaseDatos;

namespace Ghips.Autotriaje.Infrastructure.Repositorios;

internal sealed class RepositorioPacientes(Procedimientos bd) : IRepositorioPacientes
{
    public async Task<Paciente?> BuscarPorDocumentoAsync(
        int idTipoDocumento, string nroDocumento, CancellationToken cancelacion) =>
        (await bd.BuscarAsync<FilaPaciente>(
            "usp_Paciente_ObtenerPorDocumento",
            new { IdTipoDocumento = idTipoDocumento, NroDocumento = nroDocumento },
            cancelacion))?.APaciente();

    public async Task<Paciente?> BuscarPorIdAsync(int idPaciente, CancellationToken cancelacion) =>
        (await bd.BuscarAsync<FilaPaciente>(
            "usp_Paciente_ObtenerPorId", new { IdPaciente = idPaciente }, cancelacion))?.APaciente();

    public Task<(AccionPaciente Accion, bool Reactivado, Paciente Paciente)> GuardarAsync(
        DatosPaciente datos, DateTime fechaUtc, CancellationToken cancelacion) =>
        bd.LeerVariosAsync(
            "usp_Paciente_Guardar",
            new
            {
                datos.IdTipoDocumento,
                datos.NroDocumento,
                datos.PrimerNombre,
                datos.SegundoNombre,
                datos.PrimerApellido,
                datos.SegundoApellido,
                datos.IdGenero,
                FechaNacimiento = datos.FechaNacimiento.ToDateTime(TimeOnly.MinValue),
                FechaUtc = fechaUtc,
            },
            async resultados =>
            {
                var resumen = await resultados.ReadSingleAsync<FilaResumen>();
                var paciente = await resultados.ReadSingleAsync<FilaPaciente>();
                return (Enum.Parse<AccionPaciente>(resumen.Accion), resumen.Reactivado, paciente.APaciente());
            },
            cancelacion);

    private sealed record FilaResumen(string Accion, bool Reactivado);

    private sealed record FilaPaciente(
        int IdPaciente,
        int IdTipoDocumento,
        string DescripcionTipoDocumento,
        string NroDocumento,
        string PrimerNombre,
        string? SegundoNombre,
        string PrimerApellido,
        string? SegundoApellido,
        int IdGenero,
        string DescripcionGenero,
        DateTime FechaNacimiento,
        bool Activo,
        DateTime FechaCreacion,
        DateTime? FechaActualizacion)
    {
        public Paciente APaciente() => new(
            IdPaciente,
            IdTipoDocumento,
            DescripcionTipoDocumento,
            NroDocumento,
            PrimerNombre,
            SegundoNombre,
            PrimerApellido,
            SegundoApellido,
            IdGenero,
            DescripcionGenero,
            DateOnly.FromDateTime(FechaNacimiento));
    }
}
