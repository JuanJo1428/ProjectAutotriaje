using DbUp;
using DbUp.Engine;
using DbUp.Engine.Output;
using DbUp.Support;

namespace Ghips.Autotriaje.BaseDatos;

/// <summary>
/// Lleva una base de datos a la versión actual del sistema. Se puede ejecutar las veces que haga falta.
/// <list type="bullet">
/// <item><c>Cambios</c>: se aplican una sola vez, en orden. Nunca se edita uno ya publicado; se agrega otro.</item>
/// <item><c>Procedimientos</c>: se vuelven a crear siempre, así que se editan directamente.</item>
/// </list>
/// </summary>
public static class Migrador
{
    private const string TablaHistorial = "GhipsHistorialCambios";

    public static DatabaseUpgradeResult Aplicar(string cadenaConexion, IUpgradeLog log)
    {
        var ensamblado = typeof(Migrador).Assembly;

        return DeployChanges.To
            .SqlDatabase(cadenaConexion)
            .WithScriptsEmbeddedInAssembly(
                ensamblado,
                nombre => nombre.Contains(".Cambios.", StringComparison.Ordinal),
                new SqlScriptOptions { ScriptType = ScriptType.RunOnce, RunGroupOrder = 1 })
            .WithScriptsEmbeddedInAssembly(
                ensamblado,
                nombre => nombre.Contains(".Procedimientos.", StringComparison.Ordinal),
                new SqlScriptOptions { ScriptType = ScriptType.RunAlways, RunGroupOrder = 2 })
            .JournalToSqlTable("dbo", TablaHistorial)
            .WithVariablesDisabled()
            // Todo o nada: si un script falla, la base queda como estaba.
            .WithTransaction()
            .LogTo(log)
            .Build()
            .PerformUpgrade();
    }
}
