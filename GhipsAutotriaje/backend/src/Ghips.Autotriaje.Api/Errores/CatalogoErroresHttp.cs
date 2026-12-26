using Ghips.Autotriaje.Api.Observabilidad;
using Ghips.Autotriaje.Domain.Comun;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Api.Errores;

/// <summary>
/// Define el formato único de error de la API (RFC 9457, "problem details") y sus textos en español.
/// Toda respuesta de error lleva <c>codigo</c>, para que el front reaccione, y <c>traceId</c>, para ubicarla en los logs.
/// </summary>
internal static class CatalogoErroresHttp
{
    private const string CampoCodigo = "codigo";

    private static readonly Dictionary<int, (string Codigo, string Titulo)> PorEstado = new()
    {
        [StatusCodes.Status400BadRequest] = ("solicitud.invalida", "La solicitud no es válida."),
        [StatusCodes.Status401Unauthorized] = ("acceso.no_autenticado", "Debe iniciar sesión."),
        [StatusCodes.Status403Forbidden] = ("acceso.denegado", "No tiene permiso para esta operación."),
        [StatusCodes.Status404NotFound] = ("recurso.no_encontrado", "No se encontró lo solicitado."),
        [StatusCodes.Status405MethodNotAllowed] = ("solicitud.metodo_no_permitido", "La operación no está permitida."),
        [StatusCodes.Status409Conflict] = ("recurso.conflicto", "La operación entra en conflicto con el estado actual."),
        [StatusCodes.Status413PayloadTooLarge] = ("solicitud.muy_grande", "La solicitud es demasiado grande."),
        [StatusCodes.Status415UnsupportedMediaType] = ("solicitud.formato_no_soportado", "El formato enviado no está soportado."),
        [StatusCodes.Status422UnprocessableEntity] = ("negocio.regla_incumplida", "No se puede completar la operación."),
        [StatusCodes.Status500InternalServerError] = ("sistema.error_interno", "Ocurrió un error inesperado. Intente de nuevo."),
    };

    /// <summary>Completa cualquier error antes de enviarlo, venga de una regla, de una validación o del framework.</summary>
    public static void Completar(ProblemDetailsContext contexto)
    {
        var problema = contexto.ProblemDetails;
        var estado = problema.Status ?? contexto.HttpContext.Response.StatusCode;

        if (PorEstado.TryGetValue(estado, out var descripcion))
        {
            problema.Title = descripcion.Titulo;
            problema.Extensions.TryAdd(CampoCodigo, descripcion.Codigo);
        }

        problema.Extensions["traceId"] = contexto.HttpContext.IdTraza();
    }

    public static ObjectResult AProblema(this ControllerBase controlador, Error error)
    {
        var estado = error.Tipo switch
        {
            TipoError.Validacion => StatusCodes.Status400BadRequest,
            TipoError.NoEncontrado => StatusCodes.Status404NotFound,
            TipoError.Conflicto => StatusCodes.Status409Conflict,
            TipoError.ReglaNegocio => StatusCodes.Status422UnprocessableEntity,
            TipoError.Autenticacion => StatusCodes.Status401Unauthorized,
            _ => throw new ArgumentOutOfRangeException(nameof(error), error.Tipo, "Tipo de error sin código HTTP."),
        };

        var respuesta = controlador.Problem(detail: error.Mensaje, statusCode: estado);

        // Problem() ya pasó por Completar() y trae el código genérico del estado; aquí se pone el específico.
        ((ProblemDetails)respuesta.Value!).Extensions[CampoCodigo] = error.Codigo;

        return respuesta;
    }

    /// <summary>Devuelve el valor con 200, o el error con el código HTTP que le corresponde.</summary>
    public static ActionResult<T> ARespuesta<T>(this ControllerBase controlador, Resultado<T> resultado)
        where T : notnull =>
        resultado.EsExitoso ? controlador.Ok(resultado.Valor) : controlador.AProblema(resultado.Error);
}
