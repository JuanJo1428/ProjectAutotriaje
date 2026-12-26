using Ghips.Autotriaje.Application.Acceso;
using Ghips.Autotriaje.Application.Atenciones;
using Ghips.Autotriaje.Application.Catalogos;
using Ghips.Autotriaje.Application.Comun;
using Ghips.Autotriaje.Application.Pacientes;
using Ghips.Autotriaje.Application.SalaEspera;
using Ghips.Autotriaje.Infrastructure.BaseDatos;
using Ghips.Autotriaje.Infrastructure.Repositorios;
using Ghips.Autotriaje.Infrastructure.Seguridad;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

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
        servicios.AddSingleton<Procedimientos>();
        servicios.AddSingleton<IRepositorioCatalogos, RepositorioCatalogos>();
        servicios.AddSingleton<IRepositorioPacientes, RepositorioPacientes>();
        servicios.AddSingleton<IRepositorioAtenciones, RepositorioAtenciones>();
        servicios.AddSingleton<IRepositorioSalaEspera, RepositorioSalaEspera>();
        servicios.AddSingleton<IRepositorioUsuarios, RepositorioUsuarios>();
        servicios.AddSingleton<IProtectorClaves, ProtectorClaves>();

        // Los casos de uso se registran aquí porque Application no depende de ninguna librería.
        servicios.TryAddSingleton(TimeProvider.System);
        servicios.AddSingleton<Reloj>();
        servicios.AddSingleton<ServicioPacientes>();
        servicios.AddSingleton<ServicioAtenciones>();
        servicios.AddSingleton<ServicioSalaEspera>();
        servicios.AddSingleton<ServicioAcceso>();
        servicios.AddSingleton<ServicioUsuarios>();

        servicios.AddHealthChecks()
            .AddCheck<VerificacionBaseDatos>(
                "base-de-datos",
                tags: [EtiquetaDisponibilidad],
                timeout: TimeSpan.FromSeconds(3));

        return servicios;
    }
}
