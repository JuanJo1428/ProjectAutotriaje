using System.Net;
using Ghips.Autotriaje.Domain.Acceso;
using Ghips.Autotriaje.Integracion.Tests.Soporte;

namespace Ghips.Autotriaje.Integracion.Tests;

public sealed class DuracionSesionTests(ApiConBase api) : IClassFixture<ApiConBase>
{
    [Fact]
    public async Task Personal_VenceEnDoceHoras_YElQuioscoSeRenuevaConElUso()
    {
        var personal = await api.ClienteAsync(Rol.Personal);
        var quiosco = await api.ClienteAsync(Rol.Quiosco);

        api.Reloj.Adelantar(TimeSpan.FromHours(11));
        Assert.Equal(HttpStatusCode.OK, (await personal.GetAsync("/api/v1/sesion")).StatusCode);

        api.Reloj.Adelantar(TimeSpan.FromHours(2));
        Assert.Equal(HttpStatusCode.Unauthorized, (await personal.GetAsync("/api/v1/sesion")).StatusCode);

        for (var i = 0; i < 3; i++)
        {
            api.Reloj.Adelantar(TimeSpan.FromDays(20));
            Assert.Equal(HttpStatusCode.OK, (await quiosco.GetAsync("/api/v1/sesion")).StatusCode);
        }
    }
}
