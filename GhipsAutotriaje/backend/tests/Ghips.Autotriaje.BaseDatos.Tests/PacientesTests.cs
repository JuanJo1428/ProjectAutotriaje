using Ghips.Autotriaje.BaseDatos.Tests.Soporte;

namespace Ghips.Autotriaje.BaseDatos.Tests;

public sealed class PacientesTests(BaseConCatalogos bd) : IClassFixture<BaseConCatalogos>
{
    [Fact]
    public async Task Nuevo_SeCrea()
    {
        var documento = bd.NuevoDocumento();

        var resultado = await GuardarAsync(documento, "ANA");

        Assert.Equal("Creado", resultado[0][0].Accion);
        Assert.Equal(documento, resultado[1][0].NroDocumento);
        Assert.Equal("Cédula de Ciudadanía", resultado[1][0].DescripcionTipoDocumento);
        Assert.Null(resultado[1][0].FechaActualizacion);
    }

    [Theory]
    [InlineData("ANA", null, "ANA", null, "SinCambios")]
    [InlineData("JOSE", null, "JOSÉ", null, "Actualizado")]
    [InlineData("ana", null, "ANA", null, "Actualizado")]
    [InlineData("ANA", null, "ANA", "MARIA", "Actualizado")]
    [InlineData("ANA", "MARIA", "ANA", null, "Actualizado")]
    public async Task Existente_SoloSeActualizaSiCambio(
        string nombreAntes, string? segundoAntes, string nombre, string? segundo, string accion)
    {
        var documento = bd.NuevoDocumento();
        await GuardarAsync(documento, nombreAntes, segundoAntes);

        var resultado = await GuardarAsync(documento, nombre, segundo);

        Assert.Equal(accion, resultado[0][0].Accion);
        Assert.Equal(nombre, resultado[1][0].PrimerNombre);
        Assert.Equal(segundo, resultado[1][0].SegundoNombre);
        Assert.Equal(accion == "SinCambios", resultado[1][0].FechaActualizacion is null);
    }

    [Fact]
    public async Task Inactivo_SeReactivaAunqueNoCambienSusDatos()
    {
        var documento = bd.NuevoDocumento();
        await GuardarAsync(documento, "ANA");
        await bd.Bd.EjecutarAsync("UPDATE dbo.Pacientes SET Activo = 0 WHERE NroDocumento = @documento", new { documento });

        var resultado = await GuardarAsync(documento, "ANA");

        Assert.Equal("Actualizado", resultado[0][0].Accion);
        Assert.True(resultado[0][0].Reactivado);
        Assert.True(resultado[1][0].Activo);
    }

    [Fact]
    public async Task SolicitudesSimultaneas_NoDuplicanAlPaciente()
    {
        var documento = bd.NuevoDocumento();

        await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => GuardarAsync(documento, "ANA")));

        Assert.Equal(1, await bd.Bd.ValorAsync<int>(
            "SELECT COUNT(*) FROM dbo.Pacientes WHERE NroDocumento = @documento", new { documento }));
    }

    [Fact]
    public async Task DocumentoMasLargoQueLaColumna_NoSeConfundeConOtroPaciente()
    {
        const string Documento = "12345678901234567890";
        await GuardarAsync(Documento, "ANA");

        var resultado = await bd.Bd.ProcedimientoAsync(
            "usp_Paciente_ObtenerPorDocumento", new { IdTipoDocumento = 2, NroDocumento = Documento + "5" });

        Assert.Empty(resultado[0]);
    }

    [Fact]
    public async Task Catalogos_SoloMuestranLosActivos()
    {
        var tipos = await bd.Bd.ProcedimientoAsync("usp_TipoDocumento_Listar");
        var generos = await bd.Bd.ProcedimientoAsync("usp_Genero_Listar");

        Assert.Equal(["TI", "CC"], tipos[0].Select(t => (string)t.Nombre));
        Assert.Equal(["Femenino", "Masculino"], generos[0].Select(g => (string)g.Descripcion));
    }

    private Task<List<List<dynamic>>> GuardarAsync(string documento, string nombre, string? segundoNombre = null) =>
        bd.Bd.ProcedimientoAsync("usp_Paciente_Guardar", BaseConCatalogos.Paciente(documento, nombre, segundoNombre));
}
