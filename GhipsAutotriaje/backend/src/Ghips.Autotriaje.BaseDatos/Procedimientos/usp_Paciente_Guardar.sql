-- Crea al paciente o actualiza sus datos si cambiaron. Si estaba inactivo, lo reactiva.
-- Dos solicitudes simultáneas con el mismo documento no crean pacientes duplicados.
-- Los textos se reciben ya normalizados (sin espacios sobrantes y en mayúsculas).
--
-- Devuelve dos resultados:
--   1. Accion ('Creado', 'Actualizado' o 'SinCambios') y Reactivado.
--   2. El paciente, igual que usp_Paciente_ObtenerPorDocumento.
CREATE OR ALTER PROCEDURE autotriaje.usp_Paciente_Guardar
    @IdTipoDocumento INT,
    @NroDocumento    NVARCHAR(4000),
    @PrimerNombre    NVARCHAR(4000),
    @SegundoNombre   NVARCHAR(4000) = NULL,
    @PrimerApellido  NVARCHAR(4000),
    @SegundoApellido NVARCHAR(4000) = NULL,
    @IdGenero        INT,
    @FechaNacimiento DATETIME,
    @FechaUtc        DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @IdPaciente INT;
    DECLARE @Activo BIT;
    DECLARE @Accion NVARCHAR(20) = N'SinCambios';

    BEGIN TRANSACTION;

    -- HOLDLOCK reserva el documento aunque todavía no exista.
    SELECT TOP (1) @IdPaciente = IdPaciente, @Activo = Activo
    FROM dbo.Pacientes WITH (UPDLOCK, HOLDLOCK)
    WHERE NroDocumento = @NroDocumento
        AND IdTipoDocumento = @IdTipoDocumento
    ORDER BY IdPaciente;

    IF @IdPaciente IS NULL
    BEGIN
        INSERT INTO dbo.Pacientes
            (IdTipoDocumento, NroDocumento, PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido,
             IdGenero, FechaNacimiento, Activo, FechaCreacion, FechaActualizacion)
        VALUES
            (@IdTipoDocumento, @NroDocumento, @PrimerNombre, @SegundoNombre, @PrimerApellido, @SegundoApellido,
             @IdGenero, @FechaNacimiento, 1, @FechaUtc, NULL);

        SET @Accion = N'Creado';
    END
    ELSE
    BEGIN
        -- Comparación binaria para distinguir mayúsculas y tildes. EXCEPT trata dos NULL como iguales.
        UPDATE p
        SET PrimerNombre = @PrimerNombre,
            SegundoNombre = @SegundoNombre,
            PrimerApellido = @PrimerApellido,
            SegundoApellido = @SegundoApellido,
            IdGenero = @IdGenero,
            FechaNacimiento = @FechaNacimiento,
            Activo = 1,
            FechaActualizacion = @FechaUtc
        FROM dbo.Pacientes AS p
        WHERE p.IdPaciente = @IdPaciente
            AND (p.Activo = 0 OR EXISTS
            (
                SELECT @PrimerNombre COLLATE Latin1_General_BIN2, @SegundoNombre COLLATE Latin1_General_BIN2,
                       @PrimerApellido COLLATE Latin1_General_BIN2, @SegundoApellido COLLATE Latin1_General_BIN2,
                       @IdGenero, @FechaNacimiento
                EXCEPT
                SELECT p.PrimerNombre COLLATE Latin1_General_BIN2, p.SegundoNombre COLLATE Latin1_General_BIN2,
                       p.PrimerApellido COLLATE Latin1_General_BIN2, p.SegundoApellido COLLATE Latin1_General_BIN2,
                       p.IdGenero, p.FechaNacimiento
            ));

        IF @@ROWCOUNT > 0
            SET @Accion = N'Actualizado';
    END;

    COMMIT TRANSACTION;

    SELECT @Accion AS Accion, CAST(CASE WHEN @Activo = 0 THEN 1 ELSE 0 END AS BIT) AS Reactivado;

    EXEC autotriaje.usp_Paciente_ObtenerPorDocumento @IdTipoDocumento, @NroDocumento;
END;
