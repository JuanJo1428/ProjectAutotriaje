-- Se consulta en cada solicitud para comprobar que la sesión siga siendo válida.
CREATE OR ALTER PROCEDURE autotriaje.usp_Usuario_ObtenerActivo
    @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdUsuario, NombreUsuario, NombreCompleto, ClaveHash, Rol, Sello
    FROM dbo.UsuariosAutotriaje
    WHERE IdUsuario = @IdUsuario
        AND Activo = 1;
END;
