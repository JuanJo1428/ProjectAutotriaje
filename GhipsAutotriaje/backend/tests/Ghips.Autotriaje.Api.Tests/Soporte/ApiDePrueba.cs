using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Ghips.Autotriaje.Api.Tests.Soporte;

/// <summary>
/// Levanta la API completa en memoria con la configuración de producción y una base de datos
/// inalcanzable. Agrega <see cref="ErroresController"/>, que solo existe en las pruebas.
/// </summary>
public sealed class ApiDePrueba : WebApplicationFactory<Program>
{
    public CapturaLogs Logs { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Production");
        builder.UseSetting(
            "ConnectionStrings:GhipsAutotriaje",
            "Server=tcp:127.0.0.1,1;Database=NoExiste;User ID=prueba;Password=clave-de-prueba;Connect Timeout=1;ConnectRetryCount=0");
        builder.ConfigureLogging(l => l.AddProvider(Logs));
        builder.ConfigureServices(s => s.AddControllers().AddApplicationPart(typeof(ErroresController).Assembly));
    }
}
