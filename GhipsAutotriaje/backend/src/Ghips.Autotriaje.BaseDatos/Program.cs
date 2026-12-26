using DbUp.Engine.Output;
using Ghips.Autotriaje.BaseDatos;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

var cadena = new ConfigurationBuilder()
    .AddUserSecrets<Program>(optional: true)
    .AddEnvironmentVariables()
    .Build()
    .GetConnectionString("GhipsAutotriaje");

if (string.IsNullOrWhiteSpace(cadena))
{
    await Console.Error.WriteLineAsync("Falta la cadena de conexión 'ConnectionStrings:GhipsAutotriaje'.");
    return 1;
}

var destino = new SqlConnectionStringBuilder(cadena);
Console.WriteLine($"Actualizando la base '{destino.InitialCatalog}' en '{destino.DataSource}'...");

return Migrador.Aplicar(cadena, new ConsoleUpgradeLog()).Successful ? 0 : 1;
