using System.Data;
using Dapper;

namespace Ghips.Autotriaje.Infrastructure.BaseDatos;

/// <summary>
/// Única forma en que la API usa la base de datos: ejecutar procedimientos del esquema <c>autotriaje</c>.
/// Los valores siempre viajan como parámetros, nunca dentro del texto SQL.
/// </summary>
internal sealed class Procedimientos(FabricaConexionSql fabrica)
{
    public async Task<IReadOnlyList<T>> ListarAsync<T>(string nombre, object? parametros, CancellationToken cancelacion)
    {
        await using var conexion = await fabrica.AbrirAsync(cancelacion);
        return (await conexion.QueryAsync<T>(Comando(nombre, parametros, cancelacion))).AsList();
    }

    public async Task<T?> BuscarAsync<T>(string nombre, object? parametros, CancellationToken cancelacion)
    {
        await using var conexion = await fabrica.AbrirAsync(cancelacion);
        return await conexion.QuerySingleOrDefaultAsync<T>(Comando(nombre, parametros, cancelacion));
    }

    public async Task EjecutarAsync(string nombre, object? parametros, CancellationToken cancelacion)
    {
        await using var conexion = await fabrica.AbrirAsync(cancelacion);
        await conexion.ExecuteAsync(Comando(nombre, parametros, cancelacion));
    }

    /// <summary>Para procedimientos que devuelven varios resultados; <paramref name="leer"/> los recibe en orden.</summary>
    public async Task<T> LeerVariosAsync<T>(
        string nombre, object? parametros, Func<SqlMapper.GridReader, Task<T>> leer, CancellationToken cancelacion)
    {
        await using var conexion = await fabrica.AbrirAsync(cancelacion);
        await using var resultados = await conexion.QueryMultipleAsync(Comando(nombre, parametros, cancelacion));
        return await leer(resultados);
    }

    private static CommandDefinition Comando(string nombre, object? parametros, CancellationToken cancelacion) =>
        new($"autotriaje.{nombre}", parametros, commandType: CommandType.StoredProcedure, cancellationToken: cancelacion);
}

/// <summary>Números de error con los que los procedimientos informan una situación esperada.</summary>
internal static class ErroresProcedimiento
{
    public const int NoExiste = 50404;
}
