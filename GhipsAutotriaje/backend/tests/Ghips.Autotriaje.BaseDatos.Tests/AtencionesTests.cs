using Ghips.Autotriaje.BaseDatos.Tests.Soporte;
using Microsoft.Data.SqlClient;

namespace Ghips.Autotriaje.BaseDatos.Tests;

public sealed class AtencionesTests(BaseConCatalogos bd) : IClassFixture<BaseConCatalogos>
{
    private const int Si = 1;
    private const int No = 2;
    private const int Rojo = 1;
    private const int Verde = 4;

    [Fact]
    public async Task CrearDosVeces_DevuelveLaMismaAtencion()
    {
        var idPaciente = await bd.CrearPacienteAsync();

        var primera = await bd.Bd.ProcedimientoAsync("usp_Atencion_Crear", BaseConCatalogos.Atencion(idPaciente));
        var segunda = await bd.Bd.ProcedimientoAsync("usp_Atencion_Crear", BaseConCatalogos.Atencion(idPaciente));

        Assert.True(primera[0][0].Creada);
        Assert.False(segunda[0][0].Creada);
        Assert.Equal(primera[1][0].IdAtencion, segunda[1][0].IdAtencion);
    }

    [Fact]
    public async Task SolicitudesSimultaneas_CreanUnaSolaAtencion()
    {
        var idPaciente = await bd.CrearPacienteAsync();

        var resultados = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ =>
            bd.Bd.ProcedimientoAsync("usp_Atencion_Crear", BaseConCatalogos.Atencion(idPaciente))));

        Assert.Single(resultados, r => (bool)r[0][0].Creada);
        Assert.Single(resultados.Select(r => (int)r[1][0].IdAtencion).Distinct());
    }

    [Fact]
    public async Task DespuesDeSerAtendido_PuedeRegistrarseDeNuevo()
    {
        var idPaciente = await bd.CrearPacienteAsync();
        await bd.Bd.ProcedimientoAsync("usp_Atencion_Crear", BaseConCatalogos.Atencion(idPaciente));
        await bd.Bd.EjecutarAsync("UPDATE dbo.RegistrosAtencion SET Atendido = 1 WHERE IdPaciente = @idPaciente", new { idPaciente });

        var nueva = await bd.Bd.ProcedimientoAsync("usp_Atencion_Crear", BaseConCatalogos.Atencion(idPaciente));

        Assert.True(nueva[0][0].Creada);
    }

    [Fact]
    public async Task PacienteInexistente_SeRechaza() =>
        await EsperarErrorAsync(50404, bd.Bd.ProcedimientoAsync("usp_Atencion_Crear", BaseConCatalogos.Atencion(-1)));

    [Fact]
    public async Task Autotriaje_GuardaCadaPasoYTerminaConLaPrioridad()
    {
        var id = await bd.CrearAtencionAsync();
        await AsignarFlujoAsync(id, "Dolor");

        await ResponderAsync(id, 1, No);
        Assert.False(await TerminadoAsync(id));

        await ResponderAsync(id, 2, Si, Verde);

        Assert.True(await TerminadoAsync(id));
        Assert.Equal(["1:No", "2:Sí"], await RespuestasAsync(id));
        Assert.Equal(Verde, await bd.Bd.ValorAsync<int>("SELECT IdPrioridad FROM dbo.RegistrosAtencion WHERE IdAtencion = @id", new { id }));

        var detalle = (await bd.Bd.ProcedimientoAsync("usp_Atencion_ObtenerDetalle", new { IdAtencion = id }))[0][0];
        Assert.Equal("Dolor", detalle.MotivoConsulta);
        Assert.Equal("Flujo A", detalle.FlujoClinico);
    }

    [Fact]
    public async Task RepetirLaMismaRespuesta_NoLaDuplica()
    {
        var id = await bd.CrearAtencionAsync();
        await AsignarFlujoAsync(id);

        await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => ResponderAsync(id, 1, Si, Rojo)));

        Assert.Equal(["1:Sí"], await RespuestasAsync(id));
    }

    [Fact]
    public async Task CambiarUnaRespuesta_DescartaLasSiguientesPeroConservaElHistorial()
    {
        var id = await bd.CrearAtencionAsync();
        await AsignarFlujoAsync(id);
        await ResponderAsync(id, 1, No);
        await ResponderAsync(id, 2, Si);

        await ResponderAsync(id, 1, Si, Rojo);

        Assert.Equal(["1:Sí"], await RespuestasAsync(id));
        Assert.Equal(3, await bd.Bd.ValorAsync<int>("SELECT COUNT(*) FROM dbo.RespuestasPreguntasPretriaje WHERE IdAtencion = @id", new { id }));
    }

    [Fact]
    public async Task CambiarElMotivo_DescartaLasRespuestasDelFlujoAnterior()
    {
        var id = await bd.CrearAtencionAsync();
        await AsignarFlujoAsync(id);
        await ResponderAsync(id, 1, No);

        await AsignarFlujoAsync(id, "Otro motivo", idFlujo: 2);

        Assert.Empty(await RespuestasAsync(id));
    }

    [Fact]
    public async Task AutotriajeTerminado_NoSePuedeModificar()
    {
        var id = await bd.CrearAtencionAsync();
        await AsignarFlujoAsync(id);
        await ResponderAsync(id, 1, Si, Rojo);

        await EsperarErrorAsync(50409, AsignarFlujoAsync(id));
        await EsperarErrorAsync(50409, ResponderAsync(id, 1, No));
        await EsperarErrorAsync(50409, ResponderAsync(id, 1, Si, Verde));
        Assert.Equal(["1:Sí"], await RespuestasAsync(id));
    }

    [Fact]
    public async Task SinFlujoOSinAtencion_NoSeAceptanRespuestas()
    {
        var sinFlujo = await bd.CrearAtencionAsync();

        await EsperarErrorAsync(50409, ResponderAsync(sinFlujo, 1, Si));
        await EsperarErrorAsync(50404, ResponderAsync(-1, 1, Si));
    }

    [Fact]
    public async Task ReglasClinicas_SoloIncluyenLasActivas()
    {
        var reglas = await bd.Bd.ProcedimientoAsync("usp_Pretriaje_ObtenerReglas");

        Assert.Equal([2, 3, 3, 3, 2], reglas.Select(r => r.Count));
        Assert.Equal(["A001", "B002"], reglas[0].Select(f => (string)f.Codigo));
    }

    private Task<List<List<dynamic>>> AsignarFlujoAsync(int id, string motivo = "Motivo", int idFlujo = 1) =>
        bd.Bd.ProcedimientoAsync("usp_Atencion_AsignarFlujo", new
        {
            IdAtencion = id,
            MotivoConsulta = motivo,
            IdFlujoClinico = idFlujo,
            BaseConCatalogos.Fecha,
        });

    private Task<List<List<dynamic>>> ResponderAsync(int id, int pregunta, int opcion, int? prioridad = null) =>
        bd.Bd.ProcedimientoAsync("usp_Pretriaje_RegistrarRespuesta", new
        {
            IdAtencion = id,
            IdPregunta = pregunta,
            IdOpcionSeleccionada = opcion,
            IdPrioridad = prioridad,
            BaseConCatalogos.Fecha,
        });

    private Task<bool> TerminadoAsync(int id) =>
        bd.Bd.ValorAsync<bool>("SELECT AutotriajeIniciado FROM dbo.RegistrosAtencion WHERE IdAtencion = @id", new { id });

    private async Task<List<string>> RespuestasAsync(int id) =>
        [.. (await bd.Bd.ProcedimientoAsync("usp_Atencion_ObtenerDetalle", new { IdAtencion = id }))[1]
            .Select(r => $"{((string)r.Pregunta).Replace("Pregunta ", "")}:{r.Respuesta}")];

    private static async Task EsperarErrorAsync(int numero, Task operacion) =>
        Assert.Equal(numero, (await Assert.ThrowsAsync<SqlException>(() => operacion)).Number);
}
