using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Diagnostics;

namespace Ghips.Autotriaje.Api.Observabilidad;

/// <summary>
/// Registra cada solicitud con la plantilla de la ruta (<c>api/v1/pacientes/{id}</c>), nunca con la URL real,
/// que puede contener datos del paciente. Incluye el número interno de quien la hizo, para saber quién usó qué.
/// </summary>
internal sealed partial class RegistroSolicitudes(RequestDelegate siguiente, ILogger<RegistroSolicitudes> logger)
{
    public async Task InvokeAsync(HttpContext contexto)
    {
        var inicio = Stopwatch.GetTimestamp();

        try
        {
            await siguiente(contexto);
        }
        finally
        {
            var ruta = PlantillaRuta(contexto);
            var milisegundos = (long)Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;

            var usuario = contexto.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anónimo";

            SolicitudAtendida(contexto.Request.Method, ruta, contexto.Response.StatusCode, milisegundos, usuario);
        }
    }

    private static string PlantillaRuta(HttpContext contexto)
    {
        // Tras una excepción el endpoint se limpia, pero queda guardado en esta característica.
        var endpoint = contexto.GetEndpoint()
            ?? contexto.Features.Get<IExceptionHandlerFeature>()?.Endpoint;

        return (endpoint as RouteEndpoint)?.RoutePattern.RawText ?? "(ruta desconocida)";
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "{Metodo} {Ruta} respondió {Estado} en {Milisegundos} ms (usuario {IdUsuario})")]
    private partial void SolicitudAtendida(string metodo, string ruta, int estado, long milisegundos, string idUsuario);
}
