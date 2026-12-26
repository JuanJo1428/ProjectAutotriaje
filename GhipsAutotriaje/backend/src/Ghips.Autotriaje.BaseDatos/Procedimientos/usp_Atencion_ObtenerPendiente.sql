-- Atención abierta del paciente, si tiene. AutotriajeIniciado indica si ya terminó el autotriaje:
-- la aplicación anterior solo lo marca al final, y se conserva ese significado.
CREATE OR ALTER PROCEDURE autotriaje.usp_Atencion_ObtenerPendiente
    @IdPaciente INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
        IdAtencion,
        IdPaciente,
        FechaRegistro,
        EdadPaciente,
        CondicionMaternidad,
        CondicionMental,
        CondicionOncologica,
        AutotriajeIniciado,
        MotivoConsulta,
        IdPrioridad,
        IdFlujoClinico
    FROM dbo.RegistrosAtencion
    WHERE IdPaciente = @IdPaciente
        AND Atendido = 0
    ORDER BY IdAtencion;
END;
