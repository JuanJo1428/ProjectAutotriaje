using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Domain.Acceso;

/// <summary>Se exige longitud y no símbolos: una frase larga es más segura y más fácil de recordar.</summary>
public static class PoliticaClave
{
    public const int LongitudMinima = 12;
    public const int LongitudMaxima = 128;

    /// <returns>El error, o <c>null</c> si la contraseña sirve.</returns>
    public static Error? Revisar(string clave, string nombreUsuario)
    {
        if (clave.Length is < LongitudMinima or > LongitudMaxima)
        {
            return ErroresAcceso.ClaveDebil($"La contraseña debe tener entre {LongitudMinima} y {LongitudMaxima} caracteres.");
        }

        if (clave.Contains(nombreUsuario, StringComparison.OrdinalIgnoreCase))
        {
            return ErroresAcceso.ClaveDebil("La contraseña no puede contener el nombre de usuario.");
        }

        return clave.Distinct().Count() < 5
            ? ErroresAcceso.ClaveDebil("La contraseña repite muy pocos caracteres.")
            : null;
    }
}
