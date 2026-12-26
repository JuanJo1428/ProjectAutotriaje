using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Api.Controllers;

/// <summary>Información del despliegue. Permite saber qué versión tiene instalada cada cliente.</summary>
[ApiController]
[AllowAnonymous]
[Route("api/v1/sistema")]
public sealed class SistemaController : ControllerBase
{
    private static readonly string Version =
        typeof(SistemaController).Assembly.GetName().Version!.ToString(fieldCount: 3);

    /// <summary>Nombre y versión instalada.</summary>
    /// <remarks>No requiere sesión.</remarks>
    [HttpGet]
    [ProducesResponseType<InformacionSistema>(StatusCodes.Status200OK)]
    public ActionResult<InformacionSistema> Consultar() => new InformacionSistema("GHIPS", "Autotriaje", Version);
}

public sealed record InformacionSistema(string Sistema, string Modulo, string Version);
