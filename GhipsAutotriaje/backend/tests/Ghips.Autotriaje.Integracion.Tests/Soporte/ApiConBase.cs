using System.Net;
using System.Net.Http.Json;
using Ghips.Autotriaje.Api.Tests.Soporte;
using Ghips.Autotriaje.BaseDatos;
using Ghips.Autotriaje.BaseDatos.Tests.Soporte;
using Ghips.Autotriaje.Domain.Acceso;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Ghips.Autotriaje.Integracion.Tests.Soporte;

/// <summary>La API completa, con la configuración de producción, sobre una base de datos real y temporal.</summary>
public sealed class ApiConBase : IAsyncLifetime
{
    public const string Clave = "caballo verde grapa";
    public const string Administrador = "admin";

    private WebApplicationFactory<Program> _fabrica = null!;
    private int _consecutivo;

    public BaseTemporal Bd { get; private set; } = null!;

    public CapturaLogs Logs { get; } = new();

    public RelojAjustable Reloj { get; } = new();

    public IServiceProvider Servicios => _fabrica.Services;

    public async Task InitializeAsync()
    {
        Bd = await BaseTemporal.CrearAsync();
        Assert.True(Bd.Migrar().Successful);
        await Bd.EjecutarArchivoAsync("CatalogosDePrueba.sql");

        using var teclado = new StringReader($"{Clave}\n{Clave}\n");
        Assert.Equal(0, await ComandoAdministrador.EjecutarAsync(Bd.Cadena, Administrador, teclado, TextWriter.Null));

        _fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseEnvironment("Production");
            b.UseSetting("ConnectionStrings:GhipsAutotriaje", Bd.Cadena);
            b.ConfigureLogging(l => l.AddProvider(Logs));
            b.ConfigureServices(s => s.AddSingleton<TimeProvider>(Reloj));
        });
    }

    public async Task DisposeAsync()
    {
        await _fabrica.DisposeAsync();
        await Bd.DisposeAsync();
    }

    public HttpClient ClienteAnonimo() =>
        _fabrica.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    public async Task<HttpClient> ClienteAsync(string usuario, string clave = Clave)
    {
        var cliente = ClienteAnonimo();
        Assert.Equal(HttpStatusCode.OK, (await IniciarSesionAsync(cliente, usuario, clave)).StatusCode);
        return cliente;
    }

    public async Task<HttpClient> ClienteAsync(Rol rol) => await ClienteAsync((await CrearUsuarioAsync(rol)).Nombre);

    public static Task<HttpResponseMessage> IniciarSesionAsync(HttpClient cliente, string usuario, string clave) =>
        cliente.PostAsJsonAsync("/api/v1/sesion", new { nombreUsuario = usuario, clave });

    public async Task<(int Id, string Nombre)> CrearUsuarioAsync(Rol rol)
    {
        var nombre = $"usuario{Interlocked.Increment(ref _consecutivo)}";
        var administrador = await ClienteAsync(Administrador);
        var respuesta = await administrador.PostAsJsonAsync(
            "/api/v1/usuarios", new { nombreUsuario = nombre, nombreCompleto = "De Prueba", clave = Clave, rol = rol.ToString() });

        return ((await respuesta.LeerAsync()).GetProperty("idUsuario").GetInt32(), nombre);
    }

    public string NuevoDocumento() => $"{20_000_000 + Interlocked.Increment(ref _consecutivo)}";
}
