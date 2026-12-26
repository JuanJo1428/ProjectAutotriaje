using Ghips.Autotriaje.BaseDatos.Tests.Soporte;

namespace Ghips.Autotriaje.BaseDatos.Tests;

public sealed class SalaEsperaTests(BaseConCatalogos bd) : IClassFixture<BaseConCatalogos>
{
    /// <summary>Regla de negocio del hospital: población priorizada primero y luego orden de llegada.</summary>
    [Fact]
    public async Task Orden_PoblacionPriorizadaYLuegoLlegada()
    {
        var grave = await LlegaAsync(1, "30 ROJO", edad: 30);
        await LlegaAsync(2, "64", edad: 64);
        await LlegaAsync(3, "6", edad: 6);
        await LlegaAsync(4, "65", edad: 65);
        await LlegaAsync(5, "5", edad: 5);
        await LlegaAsync(6, "MATERNIDAD", maternidad: true);
        await LlegaAsync(7, "MENTAL", mental: true);
        await LlegaAsync(8, "ONCOLOGICA", oncologica: true);
        var atendido = await LlegaAsync(9, "ATENDIDO", edad: 80);
        var inactivo = await LlegaAsync(10, "INACTIVO", edad: 80);

        await bd.Bd.EjecutarAsync("""
            UPDATE dbo.RegistrosAtencion SET IdPrioridad = 1, AutotriajeIniciado = 1 WHERE IdAtencion = @grave;
            UPDATE dbo.RegistrosAtencion SET Atendido = 1 WHERE IdAtencion = @atendido;
            UPDATE dbo.RegistrosAtencion SET Activo = 0 WHERE IdAtencion = @inactivo;
            """, new { grave, atendido, inactivo });

        var sala = (await bd.Bd.ProcedimientoAsync("usp_SalaEspera_Listar"))[0];

        Assert.Equal(
            ["65", "5", "MATERNIDAD", "MENTAL", "ONCOLOGICA", "30 ROJO", "64", "6"],
            sala.Select(p => (string)p.PrimerNombre));
        Assert.Equal(1, sala.Single(p => p.IdAtencion == grave).NivelPrioridad);
    }

    private Task<int> LlegaAsync(
        int minuto, string nombre, int edad = 30, bool maternidad = false, bool mental = false, bool oncologica = false) =>
        bd.CrearAtencionAsync(edad, maternidad, mental, oncologica, BaseConCatalogos.Fecha.AddMinutes(minuto), nombre);
}
