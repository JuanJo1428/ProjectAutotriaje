using System.Data;
using Dapper;
using DbUp.Engine;
using DbUp.Engine.Output;
using Microsoft.Data.SqlClient;

namespace Ghips.Autotriaje.BaseDatos.Tests.Soporte;

/// <summary>Base de datos vacía que se borra al terminar.</summary>
public sealed class BaseTemporal : IAsyncDisposable
{
    private readonly string _nombre = $"GhipsPrueba_{Guid.NewGuid():N}";
    private string _servidor = "";

    public string Cadena { get; private set; } = "";

    public static async Task<BaseTemporal> CrearAsync()
    {
        var bd = new BaseTemporal { _servidor = await ServidorSql.ObtenerCadenaAsync() };

        await using var conexion = new SqlConnection(bd._servidor);
        await conexion.ExecuteAsync($"CREATE DATABASE {bd._nombre}");

        bd.Cadena = new SqlConnectionStringBuilder(bd._servidor) { InitialCatalog = bd._nombre }.ConnectionString;
        return bd;
    }

    public DatabaseUpgradeResult Migrar() => Migrador.Aplicar(Cadena, new NoOpUpgradeLog());

    public async Task EjecutarArchivoAsync(string archivo)
    {
        var recurso = $"{typeof(BaseTemporal).Namespace}.{archivo}";
        await using var contenido = typeof(BaseTemporal).Assembly.GetManifestResourceStream(recurso)!;
        using var lector = new StreamReader(contenido);

        await EjecutarAsync(await lector.ReadToEndAsync());
    }

    public async Task EjecutarAsync(string sql, object? datos = null)
    {
        await using var conexion = new SqlConnection(Cadena);
        await conexion.ExecuteAsync(sql, datos);
    }

    /// <summary>Ejecuta como otro usuario, en una conexión que no se reutiliza después.</summary>
    public async Task EjecutarComoAsync(string usuario, string sql)
    {
        var cadena = new SqlConnectionStringBuilder(Cadena) { Pooling = false }.ConnectionString;
        await using var conexion = new SqlConnection(cadena);
        await conexion.ExecuteAsync($"EXECUTE AS USER = '{usuario}'; {sql};");
    }

    public async Task<T> ValorAsync<T>(string sql, object? datos = null)
    {
        await using var conexion = new SqlConnection(Cadena);
        return (await conexion.ExecuteScalarAsync<T>(sql, datos))!;
    }

    public async Task<List<T>> ConsultarAsync<T>(string sql, object? datos = null)
    {
        await using var conexion = new SqlConnection(Cadena);
        return (await conexion.QueryAsync<T>(sql, datos)).AsList();
    }

    /// <summary>Ejecuta un procedimiento y devuelve todos sus resultados.</summary>
    public async Task<List<List<dynamic>>> ProcedimientoAsync(string nombre, object? parametros = null)
    {
        await using var conexion = new SqlConnection(Cadena);
        await using var lector = await conexion.ExecuteReaderAsync(
            $"autotriaje.{nombre}", parametros, commandType: CommandType.StoredProcedure);

        var resultados = new List<List<dynamic>>();

        do
        {
            // Sin columnas no hay resultado: el procedimiento solo escribe.
            if (lector.FieldCount > 0)
            {
                resultados.Add([.. lector.Parse<dynamic>()]);
            }
        }
        while (await lector.NextResultAsync());

        return resultados;
    }

    public async ValueTask DisposeAsync()
    {
        await using var conexion = new SqlConnection(_servidor);
        await conexion.ExecuteAsync(
            $"ALTER DATABASE {_nombre} SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE {_nombre};");
    }
}
