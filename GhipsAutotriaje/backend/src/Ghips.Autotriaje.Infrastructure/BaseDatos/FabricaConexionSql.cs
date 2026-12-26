using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Ghips.Autotriaje.Infrastructure.BaseDatos;

/// <summary>Único punto del sistema que abre conexiones a SQL Server. Quien la pide debe liberarla.</summary>
internal sealed class FabricaConexionSql(IOptions<OpcionesBaseDatos> opciones)
{
    private readonly string _cadenaConexion = opciones.Value.CadenaConLimiteDeEspera();

    public async Task<SqlConnection> AbrirAsync(CancellationToken cancelacion)
    {
        var conexion = new SqlConnection(_cadenaConexion);

        try
        {
            await conexion.OpenAsync(cancelacion);
            return conexion;
        }
        catch
        {
            await conexion.DisposeAsync();
            throw;
        }
    }
}
