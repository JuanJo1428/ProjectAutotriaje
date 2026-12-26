-- Todas las reglas clínicas activas. Son pocas y casi no cambian: la API las carga juntas y las guarda en memoria.
-- Se entregan todos los flujos a la vez porque una decisión puede llevar a una pregunta de otro flujo.
--
-- Devuelve cinco resultados: flujos, preguntas, opciones, decisiones y prioridades.
-- Las opciones sin pregunta (Sí/No) sirven para las preguntas que no tienen opciones propias.
CREATE OR ALTER PROCEDURE autotriaje.usp_Pretriaje_ObtenerReglas
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdFlujo, Codigo, Nombre, Descripcion
    FROM dbo.FlujosPretriaje
    WHERE Activo = 1
    ORDER BY IdFlujo;

    SELECT IdPregunta, IdFlujo, TextoPregunta, TipoRespuesta
    FROM dbo.PreguntasPretriaje
    WHERE Activo = 1
    ORDER BY IdPregunta;

    SELECT IdOpcion, IdPregunta, Texto
    FROM dbo.OpcionesPreguntaPretriaje
    WHERE Activo = 1
    ORDER BY IdOpcion;

    SELECT IdDecision, IdPregunta, IdOpcionEsperada, FinalizaFlujo, IdPreguntaSiguiente, IdPrioridad
    FROM dbo.DecisionesPretriaje
    WHERE EsActivo = 1
    ORDER BY IdDecision;

    SELECT IdPrioridad, NivelPrioridad, Color, Descripcion, TiempoMaximoAtencion
    FROM dbo.PrioridadesPretriaje
    WHERE Activo = 1
    ORDER BY NivelPrioridad;
END;
