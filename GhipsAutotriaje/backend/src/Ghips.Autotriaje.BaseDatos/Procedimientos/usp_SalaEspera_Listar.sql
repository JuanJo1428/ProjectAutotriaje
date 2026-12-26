-- Pacientes en espera. REGLA DE NEGOCIO DEL HOSPITAL: primero la población priorizada (maternidad, salud mental,
-- oncología, 5 años o menos, 65 años o más) y, dentro de cada grupo, por orden de llegada.
-- El nivel de prioridad clínica se muestra, pero no cambia el orden. No modificar sin aprobación del Product Owner.
CREATE OR ALTER PROCEDURE autotriaje.usp_SalaEspera_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.IdAtencion,
        r.FechaRegistro,
        r.EdadPaciente,
        r.CondicionMaternidad,
        r.CondicionMental,
        r.CondicionOncologica,
        r.AutotriajeIniciado,
        pr.NivelPrioridad,
        p.PrimerNombre,
        p.SegundoNombre,
        p.PrimerApellido,
        p.SegundoApellido,
        t.Nombre AS TipoDocumento,
        p.NroDocumento
    FROM dbo.RegistrosAtencion AS r
    INNER JOIN dbo.Pacientes AS p ON p.IdPaciente = r.IdPaciente
    INNER JOIN dbo.TiposDocumento AS t ON t.IdTipoDocumento = p.IdTipoDocumento
    LEFT JOIN dbo.PrioridadesPretriaje AS pr ON pr.IdPrioridad = r.IdPrioridad
    WHERE r.Activo = 1
        AND r.Atendido = 0
    ORDER BY
        CASE
            WHEN r.CondicionMaternidad = 1
                OR r.CondicionMental = 1
                OR r.CondicionOncologica = 1
                OR r.EdadPaciente <= 5
                OR r.EdadPaciente >= 65
            THEN 0
            ELSE 1
        END,
        r.FechaRegistro,
        r.IdAtencion;
END;
