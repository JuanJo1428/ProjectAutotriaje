-- Índices para las consultas frecuentes. No cambian datos ni comportamiento,
-- así que también se crean en las bases que ya usa la aplicación anterior.

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Pacientes_Documento' AND object_id = OBJECT_ID(N'dbo.Pacientes'))
    CREATE INDEX IX_Pacientes_Documento ON dbo.Pacientes (NroDocumento, IdTipoDocumento);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RegistrosAtencion_Paciente' AND object_id = OBJECT_ID(N'dbo.RegistrosAtencion'))
    CREATE INDEX IX_RegistrosAtencion_Paciente ON dbo.RegistrosAtencion (IdPaciente, Atendido);
GO

-- Solo contiene a quienes están esperando, así que la sala no se vuelve lenta al crecer el historial.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RegistrosAtencion_SalaEspera' AND object_id = OBJECT_ID(N'dbo.RegistrosAtencion'))
    CREATE INDEX IX_RegistrosAtencion_SalaEspera ON dbo.RegistrosAtencion (FechaRegistro) WHERE Activo = 1 AND Atendido = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_RespuestasPreguntasPretriaje_Atencion' AND object_id = OBJECT_ID(N'dbo.RespuestasPreguntasPretriaje'))
    CREATE INDEX IX_RespuestasPreguntasPretriaje_Atencion ON dbo.RespuestasPreguntasPretriaje (IdAtencion, IdPregunta);
GO
