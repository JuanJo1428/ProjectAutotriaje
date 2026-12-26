using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Domain.Tests.Comun;

public sealed class ResultadoTests
{
    [Fact]
    public void ConValor_EsExitosoYNoTieneError()
    {
        Resultado<int> resultado = 5;

        Assert.True(resultado.EsExitoso);
        Assert.Equal(5, resultado.Valor);
        Assert.Null(resultado.Error);
    }

    [Fact]
    public void ConError_NoEsExitosoYConservaElError()
    {
        var error = new Error("prueba.fallo", "Falló.", TipoError.Conflicto);

        Resultado<string> resultado = error;

        Assert.False(resultado.EsExitoso);
        Assert.Same(error, resultado.Error);
        Assert.Null(resultado.Valor);
    }
}
