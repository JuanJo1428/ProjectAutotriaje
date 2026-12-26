CREATE OR ALTER PROCEDURE autotriaje.usp_Paciente_ObtenerPorId
    @IdPaciente INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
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
    WHERE p.IdPaciente = @IdPaciente;
END;
