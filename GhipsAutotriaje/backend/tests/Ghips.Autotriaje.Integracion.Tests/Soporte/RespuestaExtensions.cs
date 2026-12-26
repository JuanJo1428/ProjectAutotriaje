using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Ghips.Autotriaje.Integracion.Tests.Soporte;

internal static class RespuestaExtensions
{
    public static async Task<JsonElement> LeerAsync(
        this HttpResponseMessage respuesta, HttpStatusCode esperado = HttpStatusCode.OK)
    {
        Assert.Equal(esperado, respuesta.StatusCode);
        return await respuesta.Content.ReadFromJsonAsync<JsonElement>();
    }

    public static async Task<string?> LeerCodigoAsync(this HttpResponseMessage respuesta, HttpStatusCode esperado) =>
        (await respuesta.LeerAsync(esperado)).GetProperty("codigo").GetString();
}
