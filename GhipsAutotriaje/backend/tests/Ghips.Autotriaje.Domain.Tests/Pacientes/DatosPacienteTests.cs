using Ghips.Autotriaje.Domain.Comun;
using Ghips.Autotriaje.Domain.Pacientes;

namespace Ghips.Autotriaje.Domain.Tests.Pacientes;

public sealed class DatosPacienteTests
{
    private static readonly DateOnly Hoy = new(2026, 12, 26);

    [Fact]
    public void Textos_SeNormalizan()
    {
        var datos = Crear(documento: " 123 ", nombre: " josé ", segundoNombre: "  ").Valor;

        Assert.Equal("123", datos?.NroDocumento);
        Assert.Equal("JOSÉ", datos?.PrimerNombre);
        Assert.Null(datos?.SegundoNombre);
    }

    [Fact]
    public void DatosInvalidos_SeRechazan()
    {
        Assert.Equal(ErroresPaciente.DocumentoInvalido, Crear(documento: " ").Error);
        Assert.Equal(ErroresPaciente.DocumentoInvalido, Crear(documento: new string('1', 21)).Error);
        Assert.Equal(ErroresPaciente.NombreIncompleto, Crear(nombre: " ").Error);
        Assert.Equal(ErroresPaciente.FechaNacimientoInvalida, Crear(nacimiento: Hoy).Error);
        Assert.Equal(ErroresPaciente.FechaNacimientoInvalida, Crear(nacimiento: new DateOnly(1753, 1, 1)).Error);
        Assert.True(Crear(nacimiento: Hoy.AddDays(-1)).EsExitoso);
    }

    private static Resultado<DatosPaciente> Crear(
        string documento = "123", string nombre = "ANA", string? segundoNombre = null, DateOnly? nacimiento = null) =>
        DatosPaciente.Crear(2, documento, nombre, segundoNombre, "PEREZ", null, 1, nacimiento ?? new(1990, 5, 20), Hoy);
}
