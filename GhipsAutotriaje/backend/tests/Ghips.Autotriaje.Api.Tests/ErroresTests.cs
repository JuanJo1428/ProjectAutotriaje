using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Ghips.Autotriaje.Api.Tests.Soporte;
using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Api.Tests;

public sealed class ErroresTests : IDisposable
{
    private readonly ApiDePrueba _api = new();
    private readonly HttpClient _cliente;

    public ErroresTests() => _cliente = _api.CreateClient();

    public void Dispose() => _api.Dispose();

    [Fact]
    public async Task FallaInesperada_NoRevelaDetallesNiDatosDelPaciente()
    {
        var respuesta = await _cliente.GetAsync(
            $"/pruebas/excepcion/{ErroresController.DocumentoPaciente}?nombre=JuanSecreto");

        var problema = await LeerProblema(respuesta, HttpStatusCode.InternalServerError, "sistema.error_interno");

        Assert.DoesNotContain(ErroresController.DocumentoPaciente, problema.GetRawText());
        Assert.DoesNotContain(ErroresController.DocumentoPaciente, _api.Logs.Texto);
        Assert.DoesNotContain("JuanSecreto", _api.Logs.Texto);
    }

    [Theory]
    [InlineData("/pruebas/regla/Conflicto")]
    [InlineData("/ruta-que-no-existe")]
    public async Task Logs_NoIncluyenLaUrlReal(string ruta)
    {
        await _cliente.GetAsync($"{ruta}?documento={ErroresController.DocumentoPaciente}");
        await _cliente.GetAsync($"{ruta}/{ErroresController.DocumentoPaciente}");

        Assert.Contains("respondió", _api.Logs.Texto);
        Assert.DoesNotContain(ErroresController.DocumentoPaciente, _api.Logs.Texto);
    }

    [Fact]
    public async Task FallaInesperada_QuedaEnLosLogsConLoNecesarioParaDiagnosticar()
    {
        var respuesta = await _cliente.GetAsync("/pruebas/excepcion/1");
        var problema = await LeerProblema(respuesta, HttpStatusCode.InternalServerError, "sistema.error_interno");

        Assert.Contains($"TraceId:{problema.GetProperty("traceId").GetString()}", _api.Logs.Texto);
        Assert.Contains("System.InvalidOperationException <- System.FormatException", _api.Logs.Texto);
        Assert.Contains(nameof(ErroresController.LanzarExcepcion), _api.Logs.Texto);
        Assert.Contains("GET pruebas/excepcion/{documento} respondió 500", _api.Logs.Texto);
    }

    [Theory]
    [InlineData(TipoError.Validacion, HttpStatusCode.BadRequest)]
    [InlineData(TipoError.NoEncontrado, HttpStatusCode.NotFound)]
    [InlineData(TipoError.Conflicto, HttpStatusCode.Conflict)]
    [InlineData(TipoError.ReglaNegocio, HttpStatusCode.UnprocessableEntity)]
    [InlineData(TipoError.Autenticacion, HttpStatusCode.Unauthorized)]
    public async Task ErrorDeNegocio_ConservaSuCodigoYSuMensaje(TipoError tipo, HttpStatusCode esperado)
    {
        var respuesta = await _cliente.GetAsync($"/pruebas/regla/{tipo}");

        var problema = await LeerProblema(respuesta, esperado, "prueba.regla");
        Assert.Equal("Explicación para el usuario.", problema.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task DatosInvalidos_IndicanElCampo()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/pruebas/validacion", new { });

        var problema = await LeerProblema(respuesta, HttpStatusCode.BadRequest, "solicitud.invalida");
        Assert.True(problema.GetProperty("errors").TryGetProperty("Nombre", out _));
    }

    [Fact]
    public async Task RutaInexistente_UsaElMismoFormato()
    {
        var respuesta = await _cliente.GetAsync("/api/v1/no-existe");

        await LeerProblema(respuesta, HttpStatusCode.NotFound, "recurso.no_encontrado");
    }

    private static async Task<JsonElement> LeerProblema(
        HttpResponseMessage respuesta,
        HttpStatusCode estado,
        string codigo)
    {
        Assert.Equal(estado, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);

        var problema = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(codigo, problema.GetProperty("codigo").GetString());
        Assert.Matches("^[0-9a-f]{32}$", problema.GetProperty("traceId").GetString());

        return problema;
    }
}
