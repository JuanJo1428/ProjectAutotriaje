using Ghips.Autotriaje.Domain.Comun;

namespace Ghips.Autotriaje.Domain.Acceso;

public static class ErroresAcceso
{
    /// <summary>
    /// Es el mismo para usuario inexistente, inactivo, bloqueado o clave errada: así nadie puede averiguar qué usuarios existen.
    /// </summary>
    public static readonly Error CredencialesInvalidas = new(
        "acceso.credenciales_invalidas",
        "Usuario o contraseña incorrectos. Tras varios intentos fallidos, el acceso se bloquea por unos minutos.",
        TipoError.Autenticacion);

    public static readonly Error ClaveActualIncorrecta = new(
        "acceso.clave_actual_incorrecta", "La contraseña actual no es correcta.", TipoError.Validacion);

    public static readonly Error UsuarioDuplicado = new(
        "usuario.duplicado", "Ya existe un usuario con ese nombre.", TipoError.Conflicto);

    public static readonly Error UsuarioNoExiste = new(
        "usuario.no_encontrado", "El usuario no existe.", TipoError.NoEncontrado);

    public static readonly Error UltimoAdministrador = new(
        "usuario.ultimo_administrador", "Debe quedar al menos un administrador activo.", TipoError.ReglaNegocio);

    public static Error ClaveDebil(string motivo) => new("usuario.clave_debil", motivo, TipoError.Validacion);
}
