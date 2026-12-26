using System.Diagnostics;

namespace Ghips.Autotriaje.Api.Observabilidad;

internal static class PrivacidadLogs
{
    /// <summary>
    /// ASP.NET Core agrega la URL real (<c>RequestPath</c>) a cada línea de log, y esa URL puede llevar
    /// el documento de un paciente. La única forma de evitarlo es silenciar la categoría que la agrega;
    /// <see cref="RegistroSolicitudes"/> la reemplaza. Se hace en código para que nadie lo
    /// reactive por accidente desde la configuración de un cliente.
    /// </summary>
    public static WebApplicationBuilder OcultarUrlEnLogs(this WebApplicationBuilder builder)
    {
        builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.None);

        // Al silenciar esa categoría, ASP.NET Core deja de crear el TraceId salvo que alguien lo escuche.
        ActivitySource.AddActivityListener(new ActivityListener
        {
            ShouldListenTo = fuente => fuente.Name == "Microsoft.AspNetCore",
            Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.PropagationData,
        });

        return builder;
    }
}
