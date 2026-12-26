-- Devuelve Resultado: 'Actualizado', 'NoExiste' o 'UltimoAdministrador' (siempre debe quedar uno activo).
CREATE OR ALTER PROCEDURE autotriaje.usp_Usuario_Actualizar
    @IdUsuario      INT,
    @NombreCompleto NVARCHAR(100),
    @Rol            NVARCHAR(20),
    @Activo         BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @OtrosAdministradores INT;
    DECLARE @EraAdministrador BIT;
    DECLARE @Resultado NVARCHAR(20) = N'Actualizado';

    BEGIN TRANSACTION;

    -- El bloqueo evita que dos administradores se retiren el uno al otro a la vez.
    SELECT
        @OtrosAdministradores = COUNT(CASE WHEN IdUsuario <> @IdUsuario AND Rol = N'Administrador' AND Activo = 1 THEN 1 END),
        @EraAdministrador = MAX(CASE WHEN IdUsuario = @IdUsuario THEN CASE WHEN Rol = N'Administrador' AND Activo = 1 THEN 1 ELSE 0 END END)
    FROM dbo.UsuariosAutotriaje WITH (UPDLOCK, HOLDLOCK);

    IF @EraAdministrador IS NULL
        SET @Resultado = N'NoExiste';
    ELSE IF @EraAdministrador = 1 AND @OtrosAdministradores = 0 AND (@Rol <> N'Administrador' OR @Activo = 0)
        SET @Resultado = N'UltimoAdministrador';
    ELSE
        UPDATE dbo.UsuariosAutotriaje
        SET NombreCompleto = @NombreCompleto,
            Rol = @Rol,
            Activo = @Activo,
            Sello = CASE WHEN Rol <> @Rol OR Activo <> @Activo THEN NEWID() ELSE Sello END
        WHERE IdUsuario = @IdUsuario;

    COMMIT TRANSACTION;

    SELECT @Resultado AS Resultado;
END;
