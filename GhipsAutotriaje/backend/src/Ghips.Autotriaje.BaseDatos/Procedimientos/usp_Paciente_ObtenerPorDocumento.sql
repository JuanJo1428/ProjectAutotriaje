-- Mismo resultado que usp_Paciente_ObtenerPorId. Incluye pacientes inactivos: al guardarlos se reactivan.
-- @NroDocumento es más largo que la columna a propósito. Si midiera lo mismo, SQL Server recortaría
-- sin avisar un documento más largo y podría devolver a otro paciente.
CREATE OR ALTER PROCEDURE autotriaje.usp_Paciente_ObtenerPorDocumento
    @IdTipoDocumento INT,
    @NroDocumento    NVARCHAR(4000)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IdPaciente INT;

    SELECT TOP (1) @IdPaciente = IdPaciente
    FROM dbo.Pacientes
    WHERE NroDocumento = @NroDocumento
        AND IdTipoDocumento = @IdTipoDocumento
    ORDER BY IdPaciente;

    EXEC autotriaje.usp_Paciente_ObtenerPorId @IdPaciente;
END;
