namespace Ghips.Autotriaje.Api.Seguridad;

internal static class CabecerasSeguridad
{
    /// <summary>
    /// Impide que el navegador guarde respuestas: el quiosco es un equipo compartido
    /// y la información de un paciente no debe quedar disponible para el siguiente.
    /// </summary>
    public static IApplicationBuilder UsarCabecerasSeguridad(this IApplicationBuilder app) =>
        app.Use((contexto, siguiente) =>
        {
            contexto.Response.OnStarting(() =>
            {
                contexto.Response.Headers.CacheControl = "no-store";
                contexto.Response.Headers.XContentTypeOptions = "nosniff";
                return Task.CompletedTask;
            });

            return siguiente(contexto);
        });
}
