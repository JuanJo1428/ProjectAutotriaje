using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Domain.Atenciones;

public static class ErroresAtencion
{
    public static readonly Error NoExiste = new(
        "atencion.no_encontrada", "La atención no existe.", TipoError.NoEncontrado);
}
