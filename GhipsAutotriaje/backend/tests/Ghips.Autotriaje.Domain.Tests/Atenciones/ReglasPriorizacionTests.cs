using Ghips.Autotriaje.Domain.Atenciones;
using Ghips.Autotriaje.Domain.Pacientes;

namespace Ghips.Autotriaje.Domain.Tests.Atenciones;

public sealed class ReglasPriorizacionTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(5, true)]
    [InlineData(6, false)]
    [InlineData(64, false)]
    [InlineData(65, true)]
    public void GrupoEtario_CincoOMenosYSesentaYCincoOMas(int edad, bool priorizado) =>
        Assert.Equal(priorizado, ReglasPriorizacion.Motivos(edad, false, false, false).Count > 0);

    [Fact]
    public void Condiciones_SeInformanTodas() =>
        Assert.Equal(
            [MotivoPriorizacion.Maternidad, MotivoPriorizacion.SaludMental, MotivoPriorizacion.Oncologica],
            ReglasPriorizacion.Motivos(30, maternidad: true, mental: true, oncologica: true));

    [Theory]
    [InlineData(IdsCatalogo.GeneroFemenino, 11, true)]
    [InlineData(IdsCatalogo.GeneroFemenino, 10, false)]
    [InlineData(IdsCatalogo.GeneroMasculino, 30, false)]
    public void Maternidad_NoAplicaAHombresNiAMenoresDeOnce(int idGenero, int edad, bool aplica) =>
        Assert.Equal(aplica, ReglasPriorizacion.AplicaMaternidad(idGenero, edad));
}
