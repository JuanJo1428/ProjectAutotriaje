-- Devuelve el IdUsuario creado, o nada si el nombre de usuario ya existe.
CREATE OR ALTER PROCEDURE autotriaje.usp_Usuario_Crear
    @NombreUsuario  NVARCHAR(50),
    @NombreCompleto NVARCHAR(100),
    @ClaveHash      NVARCHAR(200),
    @Rol            NVARCHAR(20),
    @FechaUtc       DATETIME2(0)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.UsuariosAutotriaje (NombreUsuario, NombreCompleto, ClaveHash, Rol, FechaCreacionUtc)
    OUTPUT inserted.IdUsuario
    SELECT @NombreUsuario, @NombreCompleto, @ClaveHash, @Rol, @FechaUtc
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.UsuariosAutotriaje WITH (UPDLOCK, HOLDLOCK) WHERE NombreUsuario = @NombreUsuario
    );
END;
