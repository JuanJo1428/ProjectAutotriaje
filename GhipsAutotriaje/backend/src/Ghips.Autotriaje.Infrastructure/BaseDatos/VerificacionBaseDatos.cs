using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Ghips.Autotriaje.Infrastructure.BaseDatos;

/// <summary>Comprueba que la base de datos responde a una consulta, no solo que acepta la conexión.</summary>
internal sealed class VerificacionBaseDatos(FabricaConexionSql fabrica) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var conexion = await fabrica.AbrirAsync(cancellationToken);
            await using var comando = conexion.CreateCommand();
            comando.CommandText = "SELECT 1";
            await comando.ExecuteScalarAsync(cancellationToken);

            return HealthCheckResult.Healthy();
        }
        catch (SqlException ex)
        {
            // El número de error de SQL Server basta para diagnosticar sin escribir usuario ni servidor en los logs.
            return new HealthCheckResult(
                context.Registration.FailureStatus,
                $"SQL Server no está disponible (error {ex.Number}).");
        }
    }
}
