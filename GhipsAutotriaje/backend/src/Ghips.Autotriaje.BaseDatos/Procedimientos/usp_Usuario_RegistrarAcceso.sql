CREATE OR ALTER PROCEDURE autotriaje.usp_Usuario_RegistrarAcceso
    @IdUsuario INT,
    @FechaUtc  DATETIME2(0)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.UsuariosAutotriaje
    SET IntentosFallidos = 0,
        BloqueadoHastaUtc = NULL,
        UltimoAccesoUtc = @FechaUtc
    WHERE IdUsuario = @IdUsuario;
END;
