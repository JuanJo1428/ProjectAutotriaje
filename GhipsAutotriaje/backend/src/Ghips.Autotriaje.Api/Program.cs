using System.Text.Json;
using System.Text.Json.Serialization;
using Ghips.Autotriaje.Api.Errores;
using Ghips.Autotriaje.Api.Observabilidad;
using Ghips.Autotriaje.Api.Seguridad;
using Ghips.Autotriaje.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(o =>
{
    o.AddServerHeader = false;
    o.Limits.MaxRequestBodySize = 64 * 1024; // Ningún formulario se acerca a este tamaño.
});
builder.OcultarUrlEnLogs();

builder.Services.AgregarInfraestructura(builder.Configuration);
builder.Services.AgregarSesion(builder.Configuration);

builder.Services.AddControllers().AddJsonOptions(o => ConfigurarJson(o.JsonSerializerOptions));
builder.Services.ConfigureHttpJsonOptions(o => ConfigurarJson(o.SerializerOptions)); // La usa la documentación.
builder.Services.AddOpenApi(o => o.AddDocumentTransformer((documento, _, _) =>
{
    documento.Info.Title = "GHIPS Autotriaje";
    documento.Info.Version = "v1";
    return Task.CompletedTask;
}));
builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = CatalogoErroresHttp.Completar);
builder.Services.AddExceptionHandler<ManejadorExcepciones>();

var app = builder.Build();

app.UseMiddleware<RegistroSolicitudes>();
app.UsarCabecerasSeguridad();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

// Todo exige haber iniciado sesión, salvo lo marcado con [AllowAnonymous].
app.MapControllers().RequireAuthorization();

// "vivo": el proceso responde. "listo": además puede usar la base de datos.
app.MapHealthChecks("/salud/vivo", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/salud/listo", new HealthCheckOptions
{
    Predicate = v => v.Tags.Contains(RegistroServicios.EtiquetaDisponibilidad),
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Sin las opciones de Scalar que envían la definición de la API a sus servidores.
    app.MapScalarApiReference("/documentacion", o =>
    {
        o.WithTitle("GHIPS Autotriaje");
        o.ShowDeveloperTools = DeveloperToolsVisibility.Never;
        o.DisableAgent();
    });
}

await app.RunAsync();

static void ConfigurarJson(JsonSerializerOptions opciones)
{
    // Los valores fijos (roles, motivos) viajan con su nombre, y los números solo como números.
    opciones.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
    opciones.NumberHandling = JsonNumberHandling.Strict;
}
