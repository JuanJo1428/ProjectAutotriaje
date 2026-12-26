-- Registra la llegada del paciente. Si ya tiene una atención abierta devuelve esa, sin crear otra,
-- aunque la solicitud llegue dos veces (doble toque, "Volver" o reintento de red).
--
-- Devuelve dos resultados:
--   1. Creada: 1 si es nueva, 0 si ya existía.
--   2. La atención, igual que usp_Atencion_ObtenerPendiente.
-- Errores: 50404 si el paciente no existe.
CREATE OR ALTER PROCEDURE autotriaje.usp_Atencion_Crear
    @IdPaciente          INT,
    @FechaRegistro       DATETIME,
    @EdadPaciente        INT,
    @CondicionMaternidad BIT,
    @CondicionMental     BIT,
    @CondicionOncologica BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Creada BIT = 0;

    BEGIN TRANSACTION;

    -- Bloquear al paciente hace que las solicitudes simultáneas pasen de a una.
    IF NOT EXISTS (SELECT 1 FROM dbo.Pacientes WITH (UPDLOCK) WHERE IdPaciente = @IdPaciente)
        THROW 50404, N'El paciente no existe.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.RegistrosAtencion WHERE IdPaciente = @IdPaciente AND Atendido = 0)
    BEGIN
        INSERT INTO dbo.RegistrosAtencion
            (IdPaciente, FechaRegistro, EdadPaciente, CondicionMaternidad, CondicionMental, CondicionOncologica,
             AutotriajeIniciado, Atendido, Activo)
        VALUES
            (@IdPaciente, @FechaRegistro, @EdadPaciente, @CondicionMaternidad, @CondicionMental, @CondicionOncologica,
             0, 0, 1);

        SET @Creada = 1;
    END;

    COMMIT TRANSACTION;

    SELECT @Creada AS Creada;

    EXEC autotriaje.usp_Atencion_ObtenerPendiente @IdPaciente;
END;
