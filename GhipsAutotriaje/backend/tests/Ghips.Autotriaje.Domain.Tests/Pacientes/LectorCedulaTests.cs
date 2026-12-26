using Ghips.Autotriaje.Domain.Pacientes;

namespace Ghips.Autotriaje.Domain.Tests.Pacientes;

public sealed class LectorCedulaTests
{
    [Fact]
    public void LecturaCompleta_SeInterpreta()
    {
        var cedula = LectorCedula.Leer("0001020304\tPEREZ\tGOMEZ\tANA\tMARIA\tF\t19800311\tO+").Valor;

        Assert.Equal(
            new CedulaLeida(2, "1020304", "ANA", "MARIA", "PEREZ", "GOMEZ", 1, new DateOnly(1980, 3, 11)), cedula);
    }

    [Theory]
    [InlineData("500101", 1950)]
    [InlineData("990101", 1999)]
    [InlineData("490101", 2049)]
    [InlineData("080101", 2008)]
    public void FechaSinSiglo_UsaElCorteDe1950(string fecha, int anio) =>
        Assert.Equal(anio, LectorCedula.Leer($"1\tA\tB\tC\tD\tM\t{fecha}").Valor?.FechaNacimiento.Year);

    [Theory]
    [InlineData("")]
    [InlineData("123456")]
    [InlineData("1\tA\tB\tC\tD\tM")]
    [InlineData("1\tA\tB\tC\tD\tM\t19801340")]
    [InlineData("1\tA\tB\tC\tD\tM\tABCDEF")]
    [InlineData("1\tA\tB\tC\tD\tM\t1980")]
    public void LecturaDanada_DevuelveUnErrorYNoUnaFalla(string lectura) =>
        Assert.Equal(ErroresPaciente.LecturaInvalida, LectorCedula.Leer(lectura).Error);
}
