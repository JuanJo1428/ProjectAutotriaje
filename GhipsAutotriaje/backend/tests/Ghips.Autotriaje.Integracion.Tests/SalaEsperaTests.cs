using System.Text.Json;
using Ghips.Autotriaje.Domain.Acceso;
using Ghips.Autotriaje.Integracion.Tests.Soporte;

namespace Ghips.Autotriaje.Integracion.Tests;

public sealed class SalaEsperaTests(ApiConBase api) : IClassFixture<ApiConBase>
{
    /// <summary>La regla está en SQL (el orden) y en C# (los motivos): esta prueba evita que se contradigan.</summary>
    [Fact]
    public async Task Orden_CoincideConLosMotivosDePriorizacion()
    {
        await api.Bd.EjecutarAsync("""
            INSERT INTO dbo.Pacientes (IdTipoDocumento, NroDocumento, PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido, IdGenero, FechaNacimiento, Activo, FechaCreacion)
            VALUES (2, N'555', N'ANA', N'', N'PEREZ', NULL, 1, '19900520', 1, '20260101');

            INSERT INTO dbo.RegistrosAtencion (IdPaciente, FechaRegistro, EdadPaciente, CondicionMaternidad, CondicionMental, CondicionOncologica, AutotriajeIniciado, IdPrioridad, Atendido, Activo)
            SELECT 1, DATEADD(SECOND, -e.value * 60 - c.value, '2026-12-26T20:00:00'), e.value, c.value & 1, (c.value & 2) / 2, (c.value & 4) / 4, c.value & 1, 1, 0, 1
            FROM GENERATE_SERIES(0, 99) AS e CROSS JOIN GENERATE_SERIES(0, 7) AS c;
            """);
        var personal = await api.ClienteAsync(Rol.Personal);

        var sala = (await (await personal.GetAsync("/api/v1/sala-espera")).LeerAsync()).EnumerateArray().ToList();

        Assert.Equal(800, sala.Count);
        var esperado = sala
            .OrderByDescending(p => p.GetProperty("motivosPriorizacion").GetArrayLength() > 0)
            .ThenBy(p => p.GetProperty("fechaRegistro").GetDateTimeOffset());
        Assert.Equal(esperado.Select(Id), sala.Select(Id));

        var primero = sala[0];
        Assert.Equal("ANA PEREZ", primero.GetProperty("nombreCompleto").GetString());
        Assert.EndsWith("-05:00", primero.GetProperty("fechaRegistro").GetString());
        Assert.Equal(99, primero.GetProperty("minutosEspera").GetInt32());

        // El nivel solo se muestra cuando el autotriaje terminó.
        Assert.All(sala, p => Assert.Equal(
            p.GetProperty("autotriajeTerminado").GetBoolean(), p.GetProperty("nivelPrioridad").ValueKind == JsonValueKind.Number));
    }

    [Fact]
    public async Task Detalle_MuestraMotivoYRespuestas()
    {
        var id = await api.Bd.ValorAsync<int>("""
            INSERT INTO dbo.Pacientes (IdTipoDocumento, NroDocumento, PrimerNombre, PrimerApellido, IdGenero, FechaNacimiento, Activo, FechaCreacion)
            VALUES (2, N'777', N'LUIS', N'DIAZ', 2, '19900520', 1, '20260101');
            DECLARE @paciente INT = SCOPE_IDENTITY();
            INSERT INTO dbo.RegistrosAtencion (IdPaciente, FechaRegistro, EdadPaciente, CondicionMaternidad, CondicionMental, CondicionOncologica, AutotriajeIniciado, MotivoConsulta, IdFlujoClinico, IdPrioridad, Atendido, Activo)
            VALUES (@paciente, '2026-12-26T19:30:00', 36, 0, 0, 0, 1, N'Dolor de pecho', 1, 1, 1, 1);
            DECLARE @atencion INT = SCOPE_IDENTITY();
            INSERT INTO dbo.RespuestasPreguntasPretriaje (IdAtencion, IdPregunta, IdOpcionSeleccionada, Activo) VALUES (@atencion, 1, 1, 1);
            SELECT @atencion;
            """);
        var personal = await api.ClienteAsync(Rol.Personal);

        var detalle = await (await personal.GetAsync($"/api/v1/sala-espera/{id}")).LeerAsync();

        Assert.Equal("Dolor de pecho", detalle.GetProperty("motivoConsulta").GetString());
        Assert.Equal("Flujo A", detalle.GetProperty("sintomaPredominante").GetString());
        Assert.Equal(30, detalle.GetProperty("minutosEspera").GetInt32());
        var respuesta = Assert.Single(detalle.GetProperty("respuestas").EnumerateArray());
        Assert.Equal("Pregunta 1", respuesta.GetProperty("pregunta").GetString());
        Assert.Equal("Sí", respuesta.GetProperty("respuesta").GetString());
    }

    private static int Id(JsonElement paciente) => paciente.GetProperty("idAtencion").GetInt32();
}
