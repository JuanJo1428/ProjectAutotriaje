using Ghips.Autotriaje.Application.Comun;
using Ghips.Autotriaje.Application.Pacientes;
using Ghips.Autotriaje.Domain.Atenciones;
using Ghips.Autotriaje.Domain.Comun;
using Ghips.Autotriaje.Domain.Pacientes;

namespace Ghips.Autotriaje.Application.Atenciones;

/// <param name="IdAtencion">Identificador de la atención.</param>
/// <param name="Creada">Falso si el paciente ya tenía una atención abierta; en ese caso se devuelve esa.</param>
/// <param name="AutotriajeTerminado">Si ya completó el cuestionario de síntomas.</param>
/// <param name="Priorizado">Si pertenece a la población que el hospital atiende primero.</param>
/// <param name="MotivosPriorizacion">Por qué se priorizó.</param>
public sealed record AtencionRegistrada(
    int IdAtencion,
    bool Creada,
    bool AutotriajeTerminado,
    bool Priorizado,
    IReadOnlyList<MotivoPriorizacion> MotivosPriorizacion);

public sealed class ServicioAtenciones(IRepositorioAtenciones atenciones, IRepositorioPacientes pacientes, Reloj reloj)
{
    public async Task<Resultado<AtencionRegistrada>> RegistrarLlegadaAsync(
        int idPaciente, bool maternidad, bool mental, bool oncologica, CancellationToken cancelacion)
    {
        var paciente = await pacientes.BuscarPorIdAsync(idPaciente, cancelacion);
        if (paciente is null)
        {
            return ErroresPaciente.NoExiste;
        }

        var edad = Edad.Calcular(paciente.FechaNacimiento, reloj.Hoy);

        var resultado = await atenciones.CrearAsync(
            new NuevaAtencion(
                idPaciente,
                reloj.Ahora.DateTime,
                edad,
                maternidad && ReglasPriorizacion.AplicaMaternidad(paciente.IdGenero, edad),
                mental,
                oncologica),
            cancelacion);

        if (resultado is not (var creada, var atencion))
        {
            return ErroresPaciente.NoExiste;
        }

        var motivos = ReglasPriorizacion.Motivos(
            atencion.EdadPaciente, atencion.CondicionMaternidad, atencion.CondicionMental, atencion.CondicionOncologica);

        return new AtencionRegistrada(
            atencion.IdAtencion, creada, atencion.AutotriajeTerminado, motivos.Count > 0, motivos);
    }
}
