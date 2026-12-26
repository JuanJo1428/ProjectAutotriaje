using Microsoft.Data.SqlClient;

namespace Ghips.Autotriaje.Infrastructure.BaseDatos;

internal sealed class OpcionesBaseDatos
{
    public const string NombreCadenaConexion = "GhipsAutotriaje";

    // No incluye la cadena recibida: podría contener la contraseña y este texto termina en los logs.
    public const string MensajeConfiguracionInvalida =
        "Falta la cadena de conexión 'ConnectionStrings:GhipsAutotriaje' o no es válida (debe indicar servidor y base de datos). "
        + "En desarrollo use 'dotnet user-secrets'; en un servidor, la variable de entorno 'ConnectionStrings__GhipsAutotriaje'. "
        + "Nunca la guarde en appsettings.json.";

    private const int SegundosParaConectar = 5;

    public string CadenaConexion { get; set; } = string.Empty;

    public bool EsValida()
    {
        try
        {
            var partes = new SqlConnectionStringBuilder(CadenaConexion);
            return !string.IsNullOrWhiteSpace(partes.DataSource)
                && !string.IsNullOrWhiteSpace(partes.InitialCatalog);
        }
        catch (Exception ex) when (ex is ArgumentException or FormatException)
        {
            return false;
        }
    }

    /// <summary>
    /// SqlClient espera 15 segundos por defecto y no siempre atiende la cancelación. Con la base caída,
    /// eso dejaría esperando al paciente y al monitoreo. Se respeta el valor si la cadena ya lo define.
    /// </summary>
    public string CadenaConLimiteDeEspera()
    {
        var partes = new SqlConnectionStringBuilder(CadenaConexion);

        if (!partes.ShouldSerialize("Connect Timeout"))
        {
            partes.ConnectTimeout = SegundosParaConectar;
        }

        return partes.ConnectionString;
    }
}
