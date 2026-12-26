using Ghips.Autotriaje.Infrastructure.BaseDatos;
using Microsoft.Data.SqlClient;

namespace Ghips.Autotriaje.Infrastructure.Tests.BaseDatos;

public sealed class OpcionesBaseDatosTests
{
    [Theory]
    [InlineData("Server=s;Database=b", 5)]
    [InlineData("Server=s;Database=b;Connect Timeout=20", 20)]
    [InlineData("Server=s;Database=b;Connection Timeout=30", 30)]
    public void LimiteDeEspera_EsCortoSalvoQueElClienteLoDefina(string cadena, int segundos)
    {
        var opciones = new OpcionesBaseDatos { CadenaConexion = cadena };

        var resultado = new SqlConnectionStringBuilder(opciones.CadenaConLimiteDeEspera());

        Assert.Equal(segundos, resultado.ConnectTimeout);
        Assert.Equal("s", resultado.DataSource);
        Assert.Equal("b", resultado.InitialCatalog);
    }
}
