using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Domain.Pacientes;

/// <summary>Datos de identificación ya validados y normalizados. Solo se obtienen con <see cref="Crear"/>.</summary>
public sealed record DatosPaciente
{
    public const int LongitudMaximaDocumento = 20;

    private static readonly DateOnly NacimientoMasAntiguo = new(1900, 1, 1);

    private DatosPaciente()
    {
    }

    public required int IdTipoDocumento { get; init; }

    public required string NroDocumento { get; init; }

    public required string PrimerNombre { get; init; }

    public string? SegundoNombre { get; init; }

    public required string PrimerApellido { get; init; }

    public string? SegundoApellido { get; init; }

    public required int IdGenero { get; init; }

    public required DateOnly FechaNacimiento { get; init; }

    public static Resultado<DatosPaciente> Crear(
        int idTipoDocumento,
        string nroDocumento,
        string primerNombre,
        string? segundoNombre,
        string primerApellido,
        string? segundoApellido,
        int idGenero,
        DateOnly fechaNacimiento,
        DateOnly hoy)
    {
        var documento = nroDocumento.Trim();

        if (documento.Length is 0 or > LongitudMaximaDocumento)
        {
            return ErroresPaciente.DocumentoInvalido;
        }

        if (Normalizar(primerNombre) is not { } nombre || Normalizar(primerApellido) is not { } apellido)
        {
            return ErroresPaciente.NombreIncompleto;
        }

        if (fechaNacimiento >= hoy || fechaNacimiento < NacimientoMasAntiguo)
        {
            return ErroresPaciente.FechaNacimientoInvalida;
        }

        return new DatosPaciente
        {
            IdTipoDocumento = idTipoDocumento,
            NroDocumento = documento,
            PrimerNombre = nombre,
            SegundoNombre = Normalizar(segundoNombre),
            PrimerApellido = apellido,
            SegundoApellido = Normalizar(segundoApellido),
            IdGenero = idGenero,
            FechaNacimiento = fechaNacimiento,
        };
    }

    /// <summary>Sin espacios a los lados y en mayúsculas, como los guarda la aplicación anterior.</summary>
    private static string? Normalizar(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim().ToUpperInvariant();
}
