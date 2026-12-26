-- Cuenta un intento de acceso y devuelve al usuario para revisar su contraseña. No devuelve nada si no existe,
-- está inactivo o está bloqueado. Se cuenta antes de revisar la contraseña para que muchos intentos simultáneos
-- no superen el límite; usp_Usuario_RegistrarAcceso deja la cuenta en cero si la contraseña era correcta.
CREATE OR ALTER PROCEDURE autotriaje.usp_Usuario_IniciarIntento
    @NombreUsuario   NVARCHAR(4000),
    @FechaUtc        DATETIME2(0),
    @MaximoIntentos  INT,
    @MinutosBloqueo  INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE u
    SET IntentosFallidos = n.Intentos,
        BloqueadoHastaUtc = CASE WHEN n.Intentos >= @MaximoIntentos THEN DATEADD(MINUTE, @MinutosBloqueo, @FechaUtc) END
    OUTPUT inserted.IdUsuario, inserted.NombreUsuario, inserted.NombreCompleto, inserted.ClaveHash, inserted.Rol, inserted.Sello
    FROM dbo.UsuariosAutotriaje AS u
    -- Un bloqueo ya vencido reinicia la cuenta.
    CROSS APPLY (SELECT CASE WHEN u.BloqueadoHastaUtc IS NULL THEN u.IntentosFallidos + 1 ELSE 1 END AS Intentos) AS n
    WHERE u.NombreUsuario = @NombreUsuario
        AND u.Activo = 1
        AND (u.BloqueadoHastaUtc IS NULL OR u.BloqueadoHastaUtc <= @FechaUtc);
END;
