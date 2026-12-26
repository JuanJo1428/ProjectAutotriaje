using System.Globalization;
using Ghips.Autotriaje.Domain.Pacientes;

namespace Ghips.Autotriaje.Domain.Tests.Pacientes;

public sealed class EdadTests
{
    [Theory]
    [InlineData("1961-12-26", 65)]
    [InlineData("1961-12-27", 64)]
    [InlineData("2020-12-27", 5)]
    [InlineData("2026-12-25", 0)]
    [InlineData("2004-02-29", 22)]
    public void CuentaAniosCumplidos(string nacimiento, int esperada) =>
        Assert.Equal(esperada, Edad.Calcular(Fecha(nacimiento), Fecha("2026-12-26")));

    [Fact]
    public void NacidoUn29DeFebrero_CumpleElPrimeroDeMarzoSiNoEsBisiesto()
    {
        Assert.Equal(21, Edad.Calcular(Fecha("2004-02-29"), Fecha("2026-02-28")));
        Assert.Equal(22, Edad.Calcular(Fecha("2004-02-29"), Fecha("2026-03-01")));
    }

    private static DateOnly Fecha(string texto) => DateOnly.Parse(texto, CultureInfo.InvariantCulture);
}
