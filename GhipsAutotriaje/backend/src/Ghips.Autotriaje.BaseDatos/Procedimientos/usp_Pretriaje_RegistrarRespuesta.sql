-- Guarda una respuesta del paciente. Si con ella termina el árbol, recibe también la prioridad y la guarda
-- en la misma transacción: nunca queda un cuestionario completo sin su resultado.
-- La prioridad la calcula la API recorriendo el árbol Manchester; aquí no se decide nada clínico.
--
-- Repetir la misma respuesta no la duplica. Cambiarla inactiva la anterior y las que le seguían,
-- porque pertenecen a otro camino del árbol.
-- Errores: 50404 y 50409 (ver usp_Atencion_ExigirEnCurso); 50409 si aún no hay flujo asignado.
CREATE OR ALTER PROCEDURE autotriaje.usp_Pretriaje_RegistrarRespuesta
    @IdAtencion           INT,
    @IdPregunta           INT,
    @IdOpcionSeleccionada INT,
    @IdPrioridad          INT = NULL,
    @Fecha                DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @IdFlujoClinico INT;
    DECLARE @IdPrioridadGuardada INT;
    DECLARE @IdRespuestaPrevia INT;
    DECLARE @IdOpcionPrevia INT;

    BEGIN TRANSACTION;

    SELECT @IdFlujoClinico = IdFlujoClinico, @IdPrioridadGuardada = IdPrioridad
    FROM dbo.RegistrosAtencion WITH (UPDLOCK)
    WHERE IdAtencion = @IdAtencion;

    SELECT TOP (1) @IdRespuestaPrevia = IdRespuesta, @IdOpcionPrevia = IdOpcionSeleccionada
    FROM dbo.RespuestasPreguntasPretriaje
    WHERE IdAtencion = @IdAtencion
        AND IdPregunta = @IdPregunta
        AND Activo = 1
    ORDER BY IdRespuesta DESC;

    -- Reintento de la respuesta final que ya se había guardado.
    IF @IdPrioridadGuardada = @IdPrioridad AND @IdOpcionPrevia = @IdOpcionSeleccionada
    BEGIN
        COMMIT TRANSACTION;
        RETURN;
    END;

    EXEC autotriaje.usp_Atencion_ExigirEnCurso @IdAtencion;

    IF @IdFlujoClinico IS NULL
        THROW 50409, N'La atención aún no tiene un flujo clínico asignado.', 1;

    IF @IdOpcionPrevia IS NULL OR @IdOpcionPrevia <> @IdOpcionSeleccionada
    BEGIN
        UPDATE dbo.RespuestasPreguntasPretriaje
        SET Activo = 0
        WHERE IdAtencion = @IdAtencion
            AND IdRespuesta >= @IdRespuestaPrevia
            AND Activo = 1;

        INSERT INTO dbo.RespuestasPreguntasPretriaje (IdAtencion, IdPregunta, IdOpcionSeleccionada, Activo)
        VALUES (@IdAtencion, @IdPregunta, @IdOpcionSeleccionada, 1);
    END;

    IF @IdPrioridad IS NOT NULL
    BEGIN
        UPDATE dbo.RegistrosAtencion
        SET IdPrioridad = @IdPrioridad,
            AutotriajeIniciado = 1,
            FechaActualizacion = @Fecha
        WHERE IdAtencion = @IdAtencion;
    END;

    COMMIT TRANSACTION;
END;
