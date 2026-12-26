using Ghips.Autotriaje.BaseDatos.Tests.Soporte;

namespace Ghips.Autotriaje.BaseDatos.Tests;

public sealed class MigradorTests
{
    private const string Columnas = """
        SELECT CONCAT(TABLE_NAME, '.', COLUMN_NAME, ' ', DATA_TYPE, '(', CHARACTER_MAXIMUM_LENGTH, ') NULL=', IS_NULLABLE,
            ' IDENTITY=', COLUMNPROPERTY(OBJECT_ID(TABLE_SCHEMA + '.' + TABLE_NAME), COLUMN_NAME, 'IsIdentity'))
        FROM INFORMATION_SCHEMA.COLUMNS
        """;

    private const string Relaciones = """
        SELECT CONCAT(OBJECT_NAME(parent_object_id), '.', COL_NAME(parent_object_id, parent_column_id), ' -> ',
            OBJECT_NAME(referenced_object_id), '.', COL_NAME(referenced_object_id, referenced_column_id))
        FROM sys.foreign_key_columns
        """;

    [Fact]
    public async Task BaseNueva_ContieneTodoLoQueDefinianLasEntidadesAnteriores()
    {
        await using var nueva = await BaseTemporal.CrearAsync();
        await using var anterior = await BaseTemporal.CrearAsync();
        Assert.True(nueva.Migrar().Successful);
        await anterior.EjecutarArchivoAsync("EsquemaAnterior.sql");

        foreach (var consulta in new[] { Columnas, Relaciones })
        {
            var esperado = await anterior.ConsultarAsync<string>(consulta);
            var obtenido = await nueva.ConsultarAsync<string>(consulta);

            Assert.NotEmpty(esperado);
            Assert.Empty(esperado.Except(obtenido));
        }
    }

    [Fact]
    public async Task BaseEnUso_ConservaSusTablasYSusDatos()
    {
        await using var bd = await BaseTemporal.CrearAsync();
        await bd.EjecutarArchivoAsync("EsquemaAnterior.sql");
        await bd.EjecutarArchivoAsync("CatalogosDePrueba.sql");
        await bd.EjecutarAsync("""
            INSERT INTO dbo.Pacientes (IdTipoDocumento, NroDocumento, PrimerNombre, PrimerApellido, IdGenero, FechaNacimiento, Activo, FechaCreacion)
            VALUES (2, N'777', N'EXISTENTE', N'PEREZ', 1, '19900520', 1, '20260101');
            """);
        var columnasAntes = await bd.ConsultarAsync<string>(Columnas);

        var resultado = bd.Migrar();

        Assert.True(resultado.Successful, resultado.Error?.Message);
        Assert.Empty(columnasAntes.Except(await bd.ConsultarAsync<string>(Columnas)));

        var paciente = (await bd.ProcedimientoAsync(
            "usp_Paciente_ObtenerPorDocumento", new { IdTipoDocumento = 2, NroDocumento = "777" }))[0];
        Assert.Equal("EXISTENTE", Assert.Single(paciente).PrimerNombre);
    }

    [Fact]
    public async Task EjecutarloDeNuevo_NoFallaNiRepiteCambios()
    {
        await using var bd = await BaseTemporal.CrearAsync();
        Assert.True(bd.Migrar().Successful);

        var segunda = bd.Migrar();

        Assert.True(segunda.Successful, segunda.Error?.Message);
        Assert.DoesNotContain(segunda.Scripts, s => s.Name.Contains(".Cambios.", StringComparison.Ordinal));
    }
}
