-- Uso interno de otros procedimientos, dentro de su transacción. Bloquea la atención y comprueba que
-- el autotriaje siga en curso.
-- Errores: 50404 si no existe; 50409 si ya terminó, ya fue atendida o está inactiva.
CREATE OR ALTER PROCEDURE autotriaje.usp_Atencion_ExigirEnCurso
    @IdAtencion INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @EnCurso BIT;

    SELECT @EnCurso = CASE WHEN Activo = 1 AND Atendido = 0 AND AutotriajeIniciado = 0 THEN 1 ELSE 0 END
    FROM dbo.RegistrosAtencion WITH (UPDLOCK)
    WHERE IdAtencion = @IdAtencion;

    IF @EnCurso IS NULL
        THROW 50404, N'La atención no existe.', 1;

    IF @EnCurso = 0
        THROW 50409, N'El autotriaje de esta atención ya no se puede modificar.', 1;
END;
