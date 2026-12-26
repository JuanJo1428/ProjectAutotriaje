using System.Net;
using System.Net.Http.Json;
using Ghips.Autotriaje.Domain.Acceso;
using Ghips.Autotriaje.Integracion.Tests.Soporte;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace Ghips.Autotriaje.Integracion.Tests;

public sealed class AccesoTests(ApiConBase api) : IClassFixture<ApiConBase>
{
    private const string OtraClave = "otra clave bien larga";

    [Fact]
    public async Task Sesion_InformaQuienEntroYSeCierra()
    {
        var (_, nombre) = await api.CrearUsuarioAsync(Rol.Personal);
        var cliente = await api.ClienteAsync(nombre);

        var sesion = await (await cliente.GetAsync("/api/v1/sesion")).LeerAsync();
        Assert.Equal(nombre, sesion.GetProperty("nombreUsuario").GetString());
        Assert.Equal("Personal", sesion.GetProperty("rol").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await cliente.DeleteAsync("/api/v1/sesion")).StatusCode);
        Assert.Equal("acceso.no_autenticado", await (await cliente.GetAsync("/api/v1/sesion")).LeerCodigoAsync(HttpStatusCode.Unauthorized));
    }

    [Fact]
    public async Task Cookie_NoLaPuedeLeerJavaScriptNiViajaSinCifrar()
    {
        var respuesta = await ApiConBase.IniciarSesionAsync(api.ClienteAnonimo(), ApiConBase.Administrador, ApiConBase.Clave);

        var cookie = Assert.Single(respuesta.Headers.GetValues("Set-Cookie"));
        Assert.Contains("httponly", cookie);
        Assert.Contains("secure", cookie);
        Assert.Contains("samesite=strict", cookie);
    }

    [Fact]
    public async Task UsuarioInexistente_YClaveErrada_RespondenLoMismo()
    {
        var (_, nombre) = await api.CrearUsuarioAsync(Rol.Personal);

        var errada = await (await ApiConBase.IniciarSesionAsync(api.ClienteAnonimo(), nombre, "x")).LeerAsync(HttpStatusCode.Unauthorized);
        var inexistente = await (await ApiConBase.IniciarSesionAsync(api.ClienteAnonimo(), "nadie", "x")).LeerAsync(HttpStatusCode.Unauthorized);

        foreach (var campo in new[] { "codigo", "title", "detail" })
        {
            Assert.Equal(errada.GetProperty(campo).GetString(), inexistente.GetProperty(campo).GetString());
        }
    }

    [Fact]
    public async Task IntentosFallidosSimultaneos_BloqueanYLuegoSeDesbloquea()
    {
        var (_, nombre) = await api.CrearUsuarioAsync(Rol.Personal);
        var cliente = api.ClienteAnonimo();
        await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => ApiConBase.IniciarSesionAsync(cliente, nombre, "errada")));

        Assert.Equal(HttpStatusCode.Unauthorized, (await ApiConBase.IniciarSesionAsync(cliente, nombre, ApiConBase.Clave)).StatusCode);

        api.Reloj.Adelantar(TimeSpan.FromMinutes(16));
        Assert.Equal(HttpStatusCode.OK, (await ApiConBase.IniciarSesionAsync(cliente, nombre, ApiConBase.Clave)).StatusCode);
    }

    [Fact]
    public async Task CuatroErroresYUnAcierto_NoBloqueanYReinicianLaCuenta()
    {
        var (_, nombre) = await api.CrearUsuarioAsync(Rol.Personal);
        var cliente = api.ClienteAnonimo();

        for (var ronda = 0; ronda < 2; ronda++)
        {
            for (var i = 0; i < 4; i++)
            {
                await ApiConBase.IniciarSesionAsync(cliente, nombre, "errada");
            }

            Assert.Equal(HttpStatusCode.OK, (await ApiConBase.IniciarSesionAsync(cliente, nombre, ApiConBase.Clave)).StatusCode);
        }
    }

    [Fact]
    public async Task UsuarioDesactivado_PierdeElAccesoDeInmediato()
    {
        var (id, nombre) = await api.CrearUsuarioAsync(Rol.Personal);
        var cliente = await api.ClienteAsync(nombre);
        var administrador = await api.ClienteAsync(ApiConBase.Administrador);

        await (await administrador.PutAsJsonAsync($"/api/v1/usuarios/{id}", new { nombreCompleto = "X", rol = "Personal", activo = false })).LeerAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/v1/sala-espera")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await ApiConBase.IniciarSesionAsync(cliente, nombre, ApiConBase.Clave)).StatusCode);
    }

    [Fact]
    public async Task CambiarLaClavePropia_ConservaEstaSesionYCierraLasDemas()
    {
        var (_, nombre) = await api.CrearUsuarioAsync(Rol.Personal);
        var aqui = await api.ClienteAsync(nombre);
        var otroEquipo = await api.ClienteAsync(nombre);

        Assert.Equal("acceso.clave_actual_incorrecta", await (await CambiarAsync(aqui, "errada", OtraClave)).LeerCodigoAsync(HttpStatusCode.BadRequest));
        Assert.Equal("usuario.clave_debil", await (await CambiarAsync(aqui, ApiConBase.Clave, "corta")).LeerCodigoAsync(HttpStatusCode.BadRequest));
        Assert.Equal(HttpStatusCode.NoContent, (await CambiarAsync(aqui, ApiConBase.Clave, OtraClave)).StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await aqui.GetAsync("/api/v1/sesion")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await otroEquipo.GetAsync("/api/v1/sesion")).StatusCode);
        await api.ClienteAsync(nombre, OtraClave);
    }

    [Fact]
    public async Task AdministradorRestableceLaClave_YDesbloquea()
    {
        var (id, nombre) = await api.CrearUsuarioAsync(Rol.Personal);
        for (var i = 0; i < 5; i++)
        {
            await ApiConBase.IniciarSesionAsync(api.ClienteAnonimo(), nombre, "errada");
        }

        var administrador = await api.ClienteAsync(ApiConBase.Administrador);
        var usuarios = await (await administrador.GetAsync("/api/v1/usuarios")).LeerAsync();
        Assert.True(usuarios.EnumerateArray().Single(u => u.GetProperty("idUsuario").GetInt32() == id).GetProperty("bloqueado").GetBoolean());

        await (await administrador.PutAsJsonAsync($"/api/v1/usuarios/{id}/clave", new { clave = OtraClave })).LeerAsync();

        await api.ClienteAsync(nombre, OtraClave);
    }

    [Fact]
    public async Task UsuarioRepetidoOInexistente_SeInforma()
    {
        var administrador = await api.ClienteAsync(ApiConBase.Administrador);
        var repetido = new { nombreUsuario = "ADMIN", nombreCompleto = "X", clave = ApiConBase.Clave, rol = "Personal" };

        Assert.Equal("usuario.duplicado", await (await administrador.PostAsJsonAsync("/api/v1/usuarios", repetido)).LeerCodigoAsync(HttpStatusCode.Conflict));
        Assert.Equal("usuario.no_encontrado", await (await administrador.PutAsJsonAsync("/api/v1/usuarios/9999", new { nombreCompleto = "X", rol = "Personal", activo = true })).LeerCodigoAsync(HttpStatusCode.NotFound));
    }

    [Theory]
    [InlineData(Rol.Quiosco, true, false, false)]
    [InlineData(Rol.Personal, true, true, false)]
    [InlineData(Rol.Administrador, true, true, true)]
    public async Task CadaRol_SoloEntraALoSuyo(Rol rol, bool registro, bool sala, bool usuarios)
    {
        var cliente = await api.ClienteAsync(rol);

        Assert.Equal(registro, (await cliente.GetAsync("/api/v1/catalogos/generos")).StatusCode == HttpStatusCode.OK);
        Assert.Equal(sala ? HttpStatusCode.OK : HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/v1/sala-espera")).StatusCode);
        Assert.Equal(sala ? HttpStatusCode.NotFound : HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/v1/sala-espera/0")).StatusCode);
        Assert.Equal(usuarios ? HttpStatusCode.OK : HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/v1/usuarios")).StatusCode);
    }

    [Fact]
    public async Task SinSesion_SoloSePuedeVerLaVersionEIniciarSesion()
    {
        var cliente = api.ClienteAnonimo();
        var operaciones = api.Servicios.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(e => e.RoutePattern.RawText!.StartsWith("api/", StringComparison.Ordinal))
            .ToList();
        var anonimas = operaciones.Where(e => e.Metadata.GetMetadata<IAllowAnonymous>() is not null).Select(e => e.RoutePattern.RawText);
        Assert.Equal(["api/v1/sesion", "api/v1/sistema"], anonimas.Order());

        foreach (var operacion in operaciones.Where(e => e.Metadata.GetMetadata<IAllowAnonymous>() is null))
        {
            var metodo = new HttpMethod(operacion.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods[0]);
            using var solicitud = new HttpRequestMessage(metodo, "/" + operacion.RoutePattern.RawText!.Replace("{idUsuario:int}", "1").Replace("{idAtencion:int}", "1"));
            solicitud.Content = metodo == HttpMethod.Get ? null : JsonContent.Create(new { });

            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.SendAsync(solicitud)).StatusCode);
        }
    }

    private static Task<HttpResponseMessage> CambiarAsync(HttpClient cliente, string claveActual, string claveNueva) =>
        cliente.PutAsJsonAsync("/api/v1/sesion/clave", new { claveActual, claveNueva });
}
