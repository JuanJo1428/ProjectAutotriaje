using System.Globalization;
using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Domain.Pacientes;

public sealed record CedulaLeida(
    int IdTipoDocumento,
    string NroDocumento,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    int IdGenero,
    DateOnly FechaNacimiento);

/// <summary>
/// Interpreta lo que envía el lector de códigos al escanear una cédula: siete campos separados por tabulador
/// (documento, dos apellidos, dos nombres, género y fecha de nacimiento).
/// </summary>
public static class LectorCedula
{
    private const int CamposEsperados = 7;

    public static Resultado<CedulaLeida> Leer(string lectura)
    {
        var campos = lectura.Trim().Split('\t');

        if (campos.Length < CamposEsperados || LeerFecha(campos[6]) is not { } nacimiento)
        {
            return ErroresPaciente.LecturaInvalida;
        }

        return new CedulaLeida(
            IdsCatalogo.CedulaCiudadania,
            SinCerosALaIzquierda(campos[0]),
            PrimerNombre: campos[3],
            SegundoNombre: campos[4],
            PrimerApellido: campos[1],
            SegundoApellido: campos[2],
            campos[5] == "M" ? IdsCatalogo.GeneroMasculino : IdsCatalogo.GeneroFemenino,
            nacimiento);
    }

    private static string SinCerosALaIzquierda(string numero)
    {
        var limpio = numero.TrimStart('0');
        return limpio.Length == 0 ? "0" : limpio;
    }

    private static DateOnly? LeerFecha(string texto)
    {
        // Cédula nueva: aammdd. Sin siglo, así que del 50 en adelante es 19xx y antes es 20xx.
        if (texto.Length == 6 && int.TryParse(texto[..2], NumberStyles.None, CultureInfo.InvariantCulture, out var anio))
        {
            texto = (anio < 50 ? "20" : "19") + texto;
        }

        // Cédula vieja: aaaammdd.
        return DateOnly.TryParseExact(texto, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha)
            ? fecha
            : null;
    }
}
