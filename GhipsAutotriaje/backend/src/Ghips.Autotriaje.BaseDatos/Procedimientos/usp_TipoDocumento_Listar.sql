CREATE OR ALTER PROCEDURE autotriaje.usp_TipoDocumento_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdTipoDocumento, Codigo, Nombre, Descripcion, MinLength, MaxLength
    FROM dbo.TiposDocumento
    WHERE Activo = 1
    ORDER BY IdTipoDocumento;
END;
