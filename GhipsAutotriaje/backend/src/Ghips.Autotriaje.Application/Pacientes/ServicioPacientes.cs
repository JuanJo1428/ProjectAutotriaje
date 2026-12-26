using Ghips.Autotriaje.Application.Atenciones;
using Ghips.Autotriaje.Application.Catalogos;
using Ghips.Autotriaje.Application.Comun;
using Ghips.Autotriaje.Domain.Atenciones;
using Ghips.Autotriaje.Domain.Comun;
using Ghips.Autotriaje.Domain.Pacientes;

namespace Ghips.Autotriaje.Application.Pacientes;

/// <param name="Accion">Qué se hizo con el paciente.</param>
/// <param name="Reactivado">El paciente estaba inactivo y volvió a quedar activo.</param>
/// <param name="Paciente">Los datos tal como quedaron guardados.</param>
/// <param name="PreguntarMaternidad">Si el quiosco debe mostrar la pregunta de maternidad.</param>
/// <param name="AtencionPendiente">Atención que ya tenía abierta; vacío si no tiene.</param>
public sealed record PacienteGuardado(
    AccionPaciente Accion,
    bool Reactivado,
    Paciente Paciente,
    bool PreguntarMaternidad,
    AtencionPendiente? AtencionPendiente);

/// <param name="AutotriajeTerminado">
/// Verdadero: ya está en la sala de espera con su prioridad. Falso: puede continuar el autotriaje.
/// </param>
public sealed record AtencionPendiente(int IdAtencion, bool AutotriajeTerminado);

public sealed class ServicioPacientes(
    IRepositorioPacientes pacientes,
    IRepositorioAtenciones atenciones,
    IRepositorioCatalogos catalogos,
    Reloj reloj)
{
    /// <returns>El paciente, o un resultado vacío si aún no está registrado.</returns>
    public async Task<Resultado<ConsultaPaciente>> ConsultarAsync(
        int idTipoDocumento, string nroDocumento, CancellationToken cancelacion)
    {
        var tipo = await BuscarTipoAsync(idTipoDocumento, cancelacion);
        if (tipo is null)
        {
            return ErroresPaciente.TipoDocumentoInvalido;
        }

        var documento = nroDocumento.Trim();
        if (documento.Length < (tipo.LongitudMinima ?? 1)
            || documento.Length > (tipo.LongitudMaxima ?? DatosPaciente.LongitudMaximaDocumento))
        {
            return ErroresPaciente.DocumentoInvalido;
        }

        return new ConsultaPaciente(await pacientes.BuscarPorDocumentoAsync(idTipoDocumento, documento, cancelacion));
    }

    public async Task<Resultado<PacienteGuardado>> GuardarAsync(DatosPaciente datos, CancellationToken cancelacion)
    {
        // La longitud por tipo de documento solo se exige al digitarlo (ConsultarAsync): una cédula escaneada
        // se acepta como viene, igual que en la aplicación anterior.
        if (await BuscarTipoAsync(datos.IdTipoDocumento, cancelacion) is null)
        {
            return ErroresPaciente.TipoDocumentoInvalido;
        }

        var generos = await catalogos.ListarGenerosAsync(cancelacion);
        if (generos.All(g => g.IdGenero != datos.IdGenero))
        {
            return ErroresPaciente.GeneroInvalido;
        }

        var (accion, reactivado, paciente) = await pacientes.GuardarAsync(datos, reloj.AhoraUtc, cancelacion);
        var pendiente = await atenciones.BuscarPendienteAsync(paciente.IdPaciente, cancelacion);

        return new PacienteGuardado(
            accion,
            reactivado,
            paciente,
            ReglasPriorizacion.AplicaMaternidad(paciente.IdGenero, Edad.Calcular(paciente.FechaNacimiento, reloj.Hoy)),
            pendiente is null ? null : new AtencionPendiente(pendiente.IdAtencion, pendiente.AutotriajeTerminado));
    }

    private async Task<TipoDocumento?> BuscarTipoAsync(int idTipoDocumento, CancellationToken cancelacion)
    {
        var tipos = await catalogos.ListarTiposDocumentoAsync(cancelacion);
        return tipos.FirstOrDefault(t => t.IdTipoDocumento == idTipoDocumento);
    }
}

/// <param name="Paciente">Vacío si el paciente aún no está registrado.</param>
public sealed record ConsultaPaciente(Paciente? Paciente);
