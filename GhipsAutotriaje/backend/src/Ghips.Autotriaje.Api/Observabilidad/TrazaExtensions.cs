using System.Diagnostics;

namespace Ghips.Autotriaje.Api.Observabilidad;

internal static class TrazaExtensions
{
    /// <summary>Identificador de la solicitud. Es el mismo valor que aparece como <c>TraceId</c> en los logs.</summary>
    public static string IdTraza(this HttpContext contexto) =>
        Activity.Current?.TraceId.ToString() ?? contexto.TraceIdentifier;
}
