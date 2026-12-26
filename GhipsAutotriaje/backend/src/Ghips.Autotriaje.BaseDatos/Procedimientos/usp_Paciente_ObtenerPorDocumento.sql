-- Incluye pacientes inactivos: quien consulta decide si los reactiva.
-- @NroDocumento es más largo que la columna a propósito. Si midiera lo mismo, SQL Server recortaría
-- sin avisar un documento más largo y podría devolver a otro paciente.
CREATE OR ALTER PROCEDURE autotriaje.usp_Paciente_ObtenerPorDocumento
    @IdTipoDocumento INT,
    @NroDocumento    NVARCHAR(4000)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
        p.IdPaciente,
        p.IdTipoDocumento,
        t.Descripcion AS DescripcionTipoDocumento,
        p.NroDocumento,
        p.PrimerNombre,
        p.SegundoNombre,
        p.PrimerApellido,
        p.SegundoApellido,
        p.IdGenero,
        g.Descripcion AS DescripcionGenero,
        p.FechaNacimiento,
        p.Activo,
        p.FechaCreacion,
        p.FechaActualizacion
    FROM dbo.Pacientes AS p
    INNER JOIN dbo.TiposDocumento AS t ON t.IdTipoDocumento = p.IdTipoDocumento
    INNER JOIN dbo.OpcionesGenero AS g ON g.IdGenero = p.IdGenero
    WHERE p.NroDocumento = @NroDocumento
        AND p.IdTipoDocumento = @IdTipoDocumento
    ORDER BY p.IdPaciente;
END;
