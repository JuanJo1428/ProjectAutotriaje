using Ghips.Autotriaje.Domain.Pacientes;

namespace Ghips.Autotriaje.Domain.Atenciones;

public enum MotivoPriorizacion
{
    GrupoEtario = 1,
    Maternidad = 2,
    SaludMental = 3,
    Oncologica = 4,
}

/// <summary>
/// Población que el hospital atiende primero. REGLA DE NEGOCIO: no modificar sin aprobación del Product Owner.
/// El orden de la sala lo aplica <c>usp_SalaEspera_Listar</c>; una prueba verifica que ambos coincidan.
/// </summary>
public static class ReglasPriorizacion
{
    private const int EdadMaximaInfancia = 5;
    private const int EdadMinimaAdultoMayor = 65;
    private const int EdadMinimaMaternidad = 11;

    public static bool AplicaMaternidad(int idGenero, int edad) =>
        idGenero != IdsCatalogo.GeneroMasculino && edad >= EdadMinimaMaternidad;

    public static IReadOnlyList<MotivoPriorizacion> Motivos(int edad, bool maternidad, bool mental, bool oncologica)
    {
        var motivos = new List<MotivoPriorizacion>();

        if (edad is <= EdadMaximaInfancia or >= EdadMinimaAdultoMayor)
        {
            motivos.Add(MotivoPriorizacion.GrupoEtario);
        }

        if (maternidad)
        {
            motivos.Add(MotivoPriorizacion.Maternidad);
        }

        if (mental)
        {
            motivos.Add(MotivoPriorizacion.SaludMental);
        }

        if (oncologica)
        {
            motivos.Add(MotivoPriorizacion.Oncologica);
        }

        return motivos;
    }
}
