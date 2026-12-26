using System.Net;
using System.Net.Http.Json;
using Ghips.Autotriaje.Integracion.Tests.Soporte;

namespace Ghips.Autotriaje.Integracion.Tests;

/// <summary>Usa su propia base: las demás pruebas crean otros administradores.</summary>
public sealed class UltimoAdministradorTests(ApiConBase api) : IClassFixture<ApiConBase>
{
    [Fact]
    public async Task ElUltimoAdministrador_NoSePuedeRetirar()
    {
        var administrador = await api.ClienteAsync(ApiConBase.Administrador);
        var sinRol = await administrador.PutAsJsonAsync("/api/v1/usuarios/1", new { nombreCompleto = "X", rol = "Personal", activo = true });
        var inactivo = await administrador.PutAsJsonAsync("/api/v1/usuarios/1", new { nombreCompleto = "X", rol = "Administrador", activo = false });

        Assert.Equal("usuario.ultimo_administrador", await sinRol.LeerCodigoAsync(HttpStatusCode.UnprocessableEntity));
        Assert.Equal("usuario.ultimo_administrador", await inactivo.LeerCodigoAsync(HttpStatusCode.UnprocessableEntity));
    }
}
