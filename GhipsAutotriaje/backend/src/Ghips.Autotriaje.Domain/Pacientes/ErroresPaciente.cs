using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Domain.Pacientes;

public static class ErroresPaciente
{
    public static readonly Error DocumentoInvalido = new(
        "paciente.documento_invalido", "El documento no cumple con el formato correcto.", TipoError.Validacion);

    public static readonly Error TipoDocumentoInvalido = new(
        "paciente.tipo_documento_invalido", "Debe seleccionar el tipo de documento.", TipoError.Validacion);

    public static readonly Error GeneroInvalido = new(
        "paciente.genero_invalido", "Debe seleccionar el sexo biológico.", TipoError.Validacion);

    public static readonly Error NombreIncompleto = new(
        "paciente.nombre_incompleto", "Debe ingresar el primer nombre y el primer apellido.", TipoError.Validacion);

    public static readonly Error FechaNacimientoInvalida = new(
        "paciente.fecha_nacimiento_invalida", "La fecha de nacimiento no es válida.", TipoError.Validacion);

    public static readonly Error LecturaInvalida = new(
        "paciente.lectura_invalida", "No se pudo leer el documento. Intente de nuevo o ingrese sus datos.", TipoError.Validacion);

    public static readonly Error NoExiste = new(
        "paciente.no_encontrado", "El paciente no existe.", TipoError.NoEncontrado);
}
