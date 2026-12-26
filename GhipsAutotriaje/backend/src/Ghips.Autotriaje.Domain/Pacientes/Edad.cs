namespace Ghips.Autotriaje.Domain.Pacientes;

public static class Edad
{
    /// <summary>Años cumplidos en la fecha indicada.</summary>
    public static int Calcular(DateOnly nacimiento, DateOnly hoy)
    {
        var edad = hoy.Year - nacimiento.Year;

        return nacimiento > hoy.AddYears(-edad) ? edad - 1 : edad;
    }
}
