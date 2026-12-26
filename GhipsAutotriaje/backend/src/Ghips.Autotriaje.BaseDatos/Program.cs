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

// Sin argumentos actualiza la base. Con "administrador <usuario>" crea un administrador o le cambia la contraseña.
if (args is ["administrador", var nombreUsuario])
{
    return await ComandoAdministrador.EjecutarAsync(cadena, nombreUsuario, Console.In, Console.Out);
}

if (args.Length > 0)
{
    await Console.Error.WriteLineAsync("Comando desconocido. Use: administrador <usuario>, o ninguno para actualizar la base.");
    return 1;
}

var destino = new SqlConnectionStringBuilder(cadena);
Console.WriteLine($"Actualizando la base '{destino.InitialCatalog}' en '{destino.DataSource}'...");

return Migrador.Aplicar(cadena, new ConsoleUpgradeLog()).Successful ? 0 : 1;
