using System.ComponentModel.DataAnnotations;
using Ghips.Autotriaje.Api.Errores;
using Ghips.Autotriaje.Domain.Comun;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Api.Tests.Soporte;

[ApiController]
[AllowAnonymous]
[Route("pruebas")]
public sealed class ErroresController : ControllerBase
{
    public const string DocumentoPaciente = "1020304050";

    [HttpGet("excepcion/{documento}")]
    public IActionResult LanzarExcepcion(string documento) =>
        throw new InvalidOperationException(
            $"Valor duplicado: {documento}",
            new FormatException($"Origen: {documento}"));

    [HttpGet("regla/{tipo}")]
    public IActionResult IncumplirRegla(TipoError tipo) =>
        this.AProblema(new Error("prueba.regla", "Explicación para el usuario.", tipo));

    [HttpPost("validacion")]
    public IActionResult Validar(DatosPrueba datos) => Ok(datos);
}

public sealed record DatosPrueba([Required] string? Nombre);
