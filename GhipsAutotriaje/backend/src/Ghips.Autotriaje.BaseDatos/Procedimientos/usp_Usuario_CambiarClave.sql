-- Además desbloquea al usuario y, al cambiar el sello, cierra todas sus sesiones.
CREATE OR ALTER PROCEDURE autotriaje.usp_Usuario_CambiarClave
    @IdUsuario INT,
    @ClaveHash NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.UsuariosAutotriaje
    SET ClaveHash = @ClaveHash,
        Sello = NEWID(),
        IntentosFallidos = 0,
        BloqueadoHastaUtc = NULL
    WHERE IdUsuario = @IdUsuario;
END;
