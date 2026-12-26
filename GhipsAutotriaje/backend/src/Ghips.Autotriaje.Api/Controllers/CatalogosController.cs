using Ghips.Autotriaje.Api.Seguridad;
using Ghips.Autotriaje.Application.Catalogos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Api.Controllers;

/// <summary>Listas para llenar el formulario de registro.</summary>
[ApiController]
[Authorize(Roles = Permisos.RegistrarPacientes)]
[Route("api/v1/catalogos")]
public sealed class CatalogosController(IRepositorioCatalogos catalogos) : ControllerBase
{
    /// <summary>Tipos de documento, con la longitud que admite cada uno.</summary>
    [HttpGet("tipos-documento")]
    public Task<IReadOnlyList<TipoDocumento>> ListarTiposDocumento(CancellationToken cancelacion) =>
        catalogos.ListarTiposDocumentoAsync(cancelacion);

    /// <summary>Opciones de sexo biológico.</summary>
    [HttpGet("generos")]
    public Task<IReadOnlyList<Genero>> ListarGeneros(CancellationToken cancelacion) =>
        catalogos.ListarGenerosAsync(cancelacion);
}
