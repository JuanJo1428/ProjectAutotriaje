using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Ghips.Autotriaje.Api.Errores;

/// <summary>
/// Convierte las fallas inesperadas en una respuesta genérica y las registra.
/// Fuera de desarrollo no se registra el mensaje de la excepción: SQL Server, por ejemplo,
/// incluye en él los valores duplicados, que pueden ser el documento de un paciente.
/// </summary>
internal sealed partial class ManejadorExcepciones(
    IProblemDetailsService problemas,
    IHostEnvironment entorno,
    ILogger<ManejadorExcepciones> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var estado = StatusCodes.Status500InternalServerError;

        if (exception is BadHttpRequestException solicitudInvalida)
        {
            estado = solicitudInvalida.StatusCode;
        }
        else
        {
            FallaInesperada(
                Tipos(exception),
                new StackTrace(exception, fNeedFileInfo: true).ToString(),
                entorno.IsDevelopment() ? exception : null);
        }

        httpContext.Response.StatusCode = estado;

        return await problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails { Status = estado },
        });
    }

    private static string Tipos(Exception? exception)
    {
        var tipos = new List<string>();

        for (var actual = exception; actual is not null; actual = actual.InnerException)
        {
            tipos.Add(actual.GetType().FullName ?? actual.GetType().Name);
        }

        return string.Join(" <- ", tipos);
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Falla inesperada: {Tipos}\n{Traza}")]
    private partial void FallaInesperada(string tipos, string traza, Exception? detalle);
}
