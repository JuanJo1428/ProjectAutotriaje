using Ghips.Autotriaje.Domain.Acceso;

namespace Ghips.Autotriaje.Domain.Tests.Acceso;

public sealed class PoliticaClaveTests
{
    [Theory]
    [InlineData("corta12", false)]
    [InlineData("larga123", true)]
    [InlineData("aaaaaaaaaaaaaaa", false)]
    [InlineData("mi clave es Recepcion", false)]
    [InlineData("caballo verde grapa", true)]
    public void ExigeLongitudYQueNoSeaObvia(string clave, bool sirve) =>
        Assert.Equal(sirve, PoliticaClave.Revisar(clave, "recepcion") is null);
}
