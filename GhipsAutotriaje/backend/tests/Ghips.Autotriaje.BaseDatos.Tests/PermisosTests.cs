using Ghips.Autotriaje.BaseDatos.Tests.Soporte;
using Microsoft.Data.SqlClient;

namespace Ghips.Autotriaje.BaseDatos.Tests;

public sealed class PermisosTests(BaseConCatalogos bd) : IClassFixture<BaseConCatalogos>
{
    private const int PermisoDenegado = 229;

    [Fact]
    public async Task UsuarioDeLaApi_EjecutaProcedimientosPeroNoTocaLasTablas()
    {
        await bd.Bd.EjecutarAsync("CREATE USER api_prueba WITHOUT LOGIN; ALTER ROLE ghips_api ADD MEMBER api_prueba;");

        await bd.Bd.EjecutarComoAsync("api_prueba", "EXEC autotriaje.usp_SalaEspera_Listar");

        foreach (var sql in new[] { "SELECT * FROM dbo.Pacientes", "DELETE FROM dbo.Pacientes" })
        {
            var error = await Assert.ThrowsAsync<SqlException>(() => bd.Bd.EjecutarComoAsync("api_prueba", sql));
            Assert.Equal(PermisoDenegado, error.Number);
        }
    }
}
