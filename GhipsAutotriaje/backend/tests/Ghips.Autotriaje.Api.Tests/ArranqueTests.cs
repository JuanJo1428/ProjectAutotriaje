using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using Ghips.Autotriaje.Api.Controllers;
using Ghips.Autotriaje.Api.Tests.Soporte;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;

namespace Ghips.Autotriaje.Api.Tests;

public sealed class ArranqueTests(ApiDePrueba api) : IClassFixture<ApiDePrueba>
{
    private readonly HttpClient _cliente = api.CreateClient();

    [Fact]
    public async Task Sistema_InformaNombreYVersion()
    {
        var info = await _cliente.GetFromJsonAsync<InformacionSistema>("/api/v1/sistema");

        Assert.Equal("GHIPS", info?.Sistema);
        Assert.Matches(@"^\d+\.\d+\.\d+$", info?.Version);
    }

    [Fact]
    public async Task Respuestas_NoSeGuardanEnElNavegador()
    {
        var respuesta = await _cliente.GetAsync("/api/v1/sistema");

        Assert.Equal("no-store", respuesta.Headers.CacheControl?.ToString());
        Assert.Equal("nosniff", Assert.Single(respuesta.Headers.GetValues("X-Content-Type-Options")));
    }

    [Fact]
    public async Task SinBaseDeDatos_EstaVivaPeroNoLista()
    {
        Assert.Equal(HttpStatusCode.OK, (await _cliente.GetAsync("/salud/vivo")).StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, (await _cliente.GetAsync("/salud/listo")).StatusCode);
        Assert.DoesNotContain("clave-de-prueba", api.Logs.Texto);
    }

    [Fact]
    public async Task BaseDeDatosQueNoResponde_NoDejaColgadaLaVerificacion()
    {
        // Acepta la conexión de red, pero nunca contesta.
        using var servidorMudo = new TcpListener(IPAddress.Loopback, 0);
        servidorMudo.Start();
        var puerto = ((IPEndPoint)servidorMudo.LocalEndpoint).Port;

        using var fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseSetting(
            "ConnectionStrings:GhipsAutotriaje",
            $"Server=tcp:127.0.0.1,{puerto};Database=x;User ID=x;Password=x;Connect Timeout=30"));

        var respuesta = await fabrica.CreateClient().GetAsync("/salud/listo").WaitAsync(TimeSpan.FromSeconds(10));

        Assert.Equal(HttpStatusCode.ServiceUnavailable, respuesta.StatusCode);
    }

    [Theory]
    [InlineData("/openapi/v1.json")]
    [InlineData("/documentacion")]
    public async Task DocumentacionDeLaApi_NoSePublicaEnProduccion(string ruta) =>
        Assert.Equal(HttpStatusCode.NotFound, (await _cliente.GetAsync(ruta)).StatusCode);

    [Theory]
    [InlineData("")]
    [InlineData("Server=servidor;Password=secreta")]
    [InlineData("texto sin formato secreta")]
    public void ConfiguracionInvalida_ImpideArrancarSinRevelarLaCadena(string cadena)
    {
        using var fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseSetting("environment", "Production");
            b.UseSetting("ConnectionStrings:GhipsAutotriaje", cadena);
        });

        var error = Assert.Throws<OptionsValidationException>(fabrica.CreateClient);

        Assert.Contains("ConnectionStrings:GhipsAutotriaje", error.Message);
        Assert.DoesNotContain("secreta", error.Message);
    }
}
