CREATE OR ALTER PROCEDURE autotriaje.usp_Genero_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdGenero, Descripcion
    FROM dbo.OpcionesGenero
    WHERE Activo = 1
    ORDER BY IdGenero;
END;
