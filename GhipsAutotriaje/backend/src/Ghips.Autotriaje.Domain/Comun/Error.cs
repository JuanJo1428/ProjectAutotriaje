namespace Ghips.Autotriaje.Domain.Comun;

/// <summary>
/// Situación esperada que impide completar una operación, por ejemplo un paciente que no existe.
/// Las fallas inesperadas (base de datos caída, errores de programación) se manejan con excepciones.
/// </summary>
/// <param name="Codigo">Identificador estable que el front usa para reaccionar, por ejemplo <c>paciente.no_encontrado</c>.</param>
/// <param name="Mensaje">Texto en español que se puede mostrar al usuario. No debe incluir datos del paciente.</param>
/// <param name="Tipo">Clase de error; la API la traduce a un código HTTP.</param>
public sealed record Error(string Codigo, string Mensaje, TipoError Tipo);

public enum TipoError
{
    Validacion = 1,
    NoEncontrado = 2,
    Conflicto = 3,
    ReglaNegocio = 4,
    Autenticacion = 5,
}
