-- Lo que ve el personal al abrir a un paciente de la sala de espera.
-- Devuelve dos resultados: la atención (vacío si no existe) y sus respuestas vigentes, en el orden en que se dieron.
CREATE OR ALTER PROCEDURE autotriaje.usp_Atencion_ObtenerDetalle
    @IdAtencion INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT r.IdAtencion, r.FechaRegistro, r.MotivoConsulta, f.Nombre AS FlujoClinico
    FROM dbo.RegistrosAtencion AS r
    LEFT JOIN dbo.FlujosPretriaje AS f ON f.IdFlujo = r.IdFlujoClinico
    WHERE r.IdAtencion = @IdAtencion;

    SELECT p.TextoPregunta AS Pregunta, o.Texto AS Respuesta
    FROM dbo.RespuestasPreguntasPretriaje AS s
    INNER JOIN dbo.PreguntasPretriaje AS p ON p.IdPregunta = s.IdPregunta
    INNER JOIN dbo.OpcionesPreguntaPretriaje AS o ON o.IdOpcion = s.IdOpcionSeleccionada
    WHERE s.IdAtencion = @IdAtencion
        AND s.Activo = 1
    ORDER BY s.IdRespuesta;
END;
