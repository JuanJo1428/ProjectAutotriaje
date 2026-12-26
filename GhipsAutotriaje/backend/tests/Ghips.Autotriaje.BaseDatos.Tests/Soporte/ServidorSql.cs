using Testcontainers.MsSql;

namespace Ghips.Autotriaje.BaseDatos.Tests.Soporte;

/// <summary>
/// SQL Server para las pruebas. Por defecto levanta uno desechable en Docker. Para usar otro, por ejemplo LocalDB,
/// defina la variable de entorno GHIPS_PRUEBAS_SQL con su cadena de conexión: se crean y se borran bases temporales.
/// </summary>
internal static class ServidorSql
{
    private static readonly Lazy<Task<string>> Cadena = new(IniciarAsync);

    public static Task<string> ObtenerCadenaAsync() => Cadena.Value;

    private static async Task<string> IniciarAsync()
    {
        if (Environment.GetEnvironmentVariable("GHIPS_PRUEBAS_SQL") is { Length: > 0 } existente)
        {
            return existente;
        }

        // Testcontainers elimina el contenedor cuando termina el proceso de pruebas.
        var contenedor = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();
        await contenedor.StartAsync();
        return contenedor.GetConnectionString();
    }
}
