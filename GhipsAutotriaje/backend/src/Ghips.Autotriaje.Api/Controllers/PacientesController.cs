using System.ComponentModel.DataAnnotations;
using Ghips.Autotriaje.Api.Errores;
using Ghips.Autotriaje.Api.Seguridad;
using Ghips.Autotriaje.Application.Comun;
using Ghips.Autotriaje.Application.Pacientes;
using Ghips.Autotriaje.Domain.Pacientes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Api.Controllers;

/// <summary>Identificación y registro de pacientes.</summary>
[ApiController]
[Authorize(Roles = Permisos.RegistrarPacientes)]
[Route("api/v1/pacientes")]
public sealed class PacientesController(ServicioPacientes pacientes, Reloj reloj) : ControllerBase
{
    /// <summary>Busca a un paciente por su documento.</summary>
    /// <remarks>
    /// Si aún no está registrado, responde 200 con <c>paciente</c> vacío. Es POST para que el documento no quede en
    /// la URL.
    /// </remarks>
    [HttpPost("consulta")]
    [ProducesResponseType<ConsultaPaciente>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConsultaPaciente>> Consultar(DatosConsulta datos, CancellationToken cancelacion) =>
        this.ARespuesta(await pacientes.ConsultarAsync(datos.IdTipoDocumento!.Value, datos.NroDocumento!, cancelacion));

    /// <summary>
    /// Interpreta la lectura del escáner de cédulas y devuelve los datos para que el paciente los confirme.
    /// </summary>
    /// <remarks>No guarda nada.</remarks>
    [HttpPost("cedula-escaneada")]
    [ProducesResponseType<CedulaLeida>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<CedulaLeida> LeerCedula(DatosLectura datos) => this.ARespuesta(LectorCedula.Leer(datos.Lectura!));

    /// <summary>Guarda los datos confirmados: crea al paciente o lo actualiza si algo cambió.</summary>
    /// <remarks>También informa si ya tiene una atención abierta y si se le debe preguntar por maternidad.</remarks>
    [HttpPost]
    [ProducesResponseType<PacienteGuardado>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PacienteGuardado>> Guardar(DatosRegistro datos, CancellationToken cancelacion)
    {
        var paciente = DatosPaciente.Crear(
            datos.IdTipoDocumento!.Value,
            datos.NroDocumento!,
            datos.PrimerNombre!,
            datos.SegundoNombre,
            datos.PrimerApellido!,
            datos.SegundoApellido,
            datos.IdGenero!.Value,
            datos.FechaNacimiento!.Value,
            reloj.Hoy);

        return paciente.EsExitoso
            ? this.ARespuesta(await pacientes.GuardarAsync(paciente.Valor, cancelacion))
            : this.AProblema(paciente.Error);
    }
}

public sealed record DatosConsulta(
    [Required(ErrorMessage = "Debe seleccionar el tipo de documento.")]
    int? IdTipoDocumento,
    [Required(ErrorMessage = "Debe ingresar el número de documento.")]
    string? NroDocumento);

/// <param name="Lectura">Texto completo que envía el escáner, con los campos separados por tabulador.</param>
public sealed record DatosLectura(
    [Required(ErrorMessage = "La lectura está vacía.")]
    [StringLength(1000, ErrorMessage = "La lectura es demasiado larga.")]
    string? Lectura);

public sealed record DatosRegistro(
    [Required(ErrorMessage = "Debe seleccionar el tipo de documento.")]
    int? IdTipoDocumento,
    [Required(ErrorMessage = "Debe ingresar el número de documento.")]
    string? NroDocumento,
    [Required(ErrorMessage = "Debe ingresar el primer nombre.")]
    [StringLength(100, ErrorMessage = "El primer nombre es demasiado largo.")]
    string? PrimerNombre,
    [Required(ErrorMessage = "Debe ingresar el primer apellido.")]
    [StringLength(100, ErrorMessage = "El primer apellido es demasiado largo.")]
    string? PrimerApellido,
    [Required(ErrorMessage = "Debe seleccionar el sexo biológico.")]
    int? IdGenero,
    [Required(ErrorMessage = "Debe ingresar la fecha de nacimiento.")]
    DateOnly? FechaNacimiento,
    [StringLength(100, ErrorMessage = "El segundo nombre es demasiado largo.")]
    string? SegundoNombre = null,
    [StringLength(100, ErrorMessage = "El segundo apellido es demasiado largo.")]
    string? SegundoApellido = null);
