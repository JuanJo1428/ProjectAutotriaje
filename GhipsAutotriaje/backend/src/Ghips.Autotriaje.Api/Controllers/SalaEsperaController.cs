using Ghips.Autotriaje.Api.Errores;
using Ghips.Autotriaje.Api.Seguridad;
using Ghips.Autotriaje.Application.SalaEspera;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Api.Controllers;

/// <summary>Sala de espera. Solo para el personal: el quiosco no tiene acceso.</summary>
[ApiController]
[Authorize(Roles = Permisos.VerSalaEspera)]
[Route("api/v1/sala-espera")]
public sealed class SalaEsperaController(ServicioSalaEspera sala) : ControllerBase
{
    /// <summary>
    /// Pacientes en espera, ya ordenados según la regla del hospital: primero la población priorizada
    /// y luego por hora de llegada.
    /// </summary>
    [HttpGet]
    public Task<IReadOnlyList<PacienteEnEspera>> Listar(CancellationToken cancelacion) => sala.ListarAsync(cancelacion);

    /// <summary>Motivo de consulta y respuestas del autotriaje de un paciente.</summary>
    [HttpGet("{idAtencion:int}")]
    [ProducesResponseType<DetalleAtencion>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DetalleAtencion>> ConsultarDetalle(int idAtencion, CancellationToken cancelacion) =>
        this.ARespuesta(await sala.ConsultarDetalleAsync(idAtencion, cancelacion));
}
