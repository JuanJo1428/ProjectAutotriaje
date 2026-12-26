CREATE OR ALTER PROCEDURE autotriaje.usp_Usuario_Listar
    @FechaUtc DATETIME2(0)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        IdUsuario,
        NombreUsuario,
        NombreCompleto,
        Rol,
        Activo,
        CAST(CASE WHEN BloqueadoHastaUtc > @FechaUtc THEN 1 ELSE 0 END AS BIT) AS Bloqueado,
        UltimoAccesoUtc
    FROM dbo.UsuariosAutotriaje
    ORDER BY NombreUsuario;
END;
