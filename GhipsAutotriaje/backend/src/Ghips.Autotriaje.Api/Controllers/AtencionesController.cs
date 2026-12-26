using System.ComponentModel.DataAnnotations;
using Ghips.Autotriaje.Api.Errores;
using Ghips.Autotriaje.Api.Seguridad;
using Ghips.Autotriaje.Application.Atenciones;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Api.Controllers;

/// <summary>Llegada de pacientes a urgencias.</summary>
[ApiController]
[Authorize(Roles = Permisos.RegistrarPacientes)]
[Route("api/v1/atenciones")]
public sealed class AtencionesController(ServicioAtenciones atenciones) : ControllerBase
{
    /// <summary>Registra la llegada de un paciente y lo pone en la sala de espera.</summary>
    /// <remarks>
    /// Si ya tenía una atención abierta, devuelve esa: repetir la solicitud no lo registra dos veces.
    /// </remarks>
    [HttpPost]
    [ProducesResponseType<AtencionRegistrada>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AtencionRegistrada>> RegistrarLlegada(
        DatosLlegada datos, CancellationToken cancelacion) =>
        this.ARespuesta(await atenciones.RegistrarLlegadaAsync(
            datos.IdPaciente!.Value,
            datos.CondicionMaternidad!.Value,
            datos.CondicionMental!.Value,
            datos.CondicionOncologica!.Value,
            cancelacion));
}

/// <summary>Las tres condiciones son obligatorias: si falta una, no se asume que la respuesta fue "no".</summary>
/// <param name="CondicionMaternidad">Se ignora cuando no aplica por sexo o edad.</param>
public sealed record DatosLlegada(
    [Required(ErrorMessage = "Debe indicar el paciente.")]
    int? IdPaciente,
    [Required(ErrorMessage = "Debe responder la pregunta de maternidad.")]
    bool? CondicionMaternidad,
    [Required(ErrorMessage = "Debe responder la pregunta de salud mental.")]
    bool? CondicionMental,
    [Required(ErrorMessage = "Debe responder la pregunta de oncología.")]
    bool? CondicionOncologica);
