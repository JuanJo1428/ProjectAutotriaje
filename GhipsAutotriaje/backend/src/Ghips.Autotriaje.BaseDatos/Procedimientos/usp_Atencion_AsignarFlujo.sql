-- Guarda el motivo de consulta y el flujo clínico elegido. Si el paciente cambia el motivo, las respuestas
-- del flujo anterior se inactivan: quedan en el historial, pero no se mezclan con las nuevas.
-- Errores: 50404 y 50409 (ver usp_Atencion_ExigirEnCurso).
CREATE OR ALTER PROCEDURE autotriaje.usp_Atencion_AsignarFlujo
    @IdAtencion     INT,
    @MotivoConsulta NVARCHAR(MAX),
    @IdFlujoClinico INT,
    @Fecha          DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    EXEC autotriaje.usp_Atencion_ExigirEnCurso @IdAtencion;

    UPDATE dbo.RegistrosAtencion
    SET MotivoConsulta = @MotivoConsulta,
        IdFlujoClinico = @IdFlujoClinico,
        FechaActualizacion = @Fecha
    WHERE IdAtencion = @IdAtencion;

    UPDATE dbo.RespuestasPreguntasPretriaje
    SET Activo = 0
    WHERE IdAtencion = @IdAtencion
        AND Activo = 1;

    COMMIT TRANSACTION;
END;
