using Ghips.Autotriaje.Infrastructure.BaseDatos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ghips.Autotriaje.Infrastructure;

public static class RegistroServicios
{
    /// <summary>Etiqueta de las verificaciones que deben pasar para que la API reciba tráfico.</summary>
    public const string EtiquetaDisponibilidad = "disponibilidad";

    public static IServiceCollection AgregarInfraestructura(
        this IServiceCollection servicios,
        IConfiguration configuracion)
    {
        servicios.AddOptions<OpcionesBaseDatos>()
            .Configure(o => o.CadenaConexion =
                configuracion.GetConnectionString(OpcionesBaseDatos.NombreCadenaConexion) ?? string.Empty)
            .Validate(o => o.EsValida(), OpcionesBaseDatos.MensajeConfiguracionInvalida)
            .ValidateOnStart();

        servicios.AddSingleton<FabricaConexionSql>();

        servicios.AddHealthChecks()
            .AddCheck<VerificacionBaseDatos>(
                "base-de-datos",
                tags: [EtiquetaDisponibilidad],
                timeout: TimeSpan.FromSeconds(3));

        return servicios;
    }
}
