-- Datos ficticios, solo para las pruebas. No son las reglas clínicas del sistema.
SET IDENTITY_INSERT dbo.TiposDocumento ON;
INSERT INTO dbo.TiposDocumento (IdTipoDocumento, Codigo, Nombre, Descripcion, Activo, MinLength, MaxLength)
VALUES (1, 10, N'TI', N'Tarjeta de Identidad', 1, 6, 11),
       (2, 20, N'CC', N'Cédula de Ciudadanía', 1, 6, 10),
       (3, 30, N'XX', N'Documento retirado', 0, 1, 5);
SET IDENTITY_INSERT dbo.TiposDocumento OFF;

SET IDENTITY_INSERT dbo.OpcionesGenero ON;
INSERT INTO dbo.OpcionesGenero (IdGenero, Descripcion, Activo) VALUES (1, N'Femenino', 1), (2, N'Masculino', 1);
SET IDENTITY_INSERT dbo.OpcionesGenero OFF;

SET IDENTITY_INSERT dbo.PrioridadesPretriaje ON;
INSERT INTO dbo.PrioridadesPretriaje (IdPrioridad, NivelPrioridad, Color, Descripcion, TiempoMaximoAtencion, Activo)
VALUES (1, 1, N'Rojo', N'Ficticia', 0, 1), (4, 4, N'Verde', N'Ficticia', 120, 1), (9, 9, N'Gris', N'Retirada', NULL, 0);
SET IDENTITY_INSERT dbo.PrioridadesPretriaje OFF;

SET IDENTITY_INSERT dbo.FlujosPretriaje ON;
INSERT INTO dbo.FlujosPretriaje (IdFlujo, Nombre, Descripcion, Codigo, Activo)
VALUES (1, N'Flujo A', NULL, N'A001', 1), (2, N'Flujo B', NULL, N'B002', 1), (3, N'Retirado', NULL, N'C003', 0);
SET IDENTITY_INSERT dbo.FlujosPretriaje OFF;

SET IDENTITY_INSERT dbo.PreguntasPretriaje ON;
INSERT INTO dbo.PreguntasPretriaje (IdPregunta, IdFlujo, TextoPregunta, TipoRespuesta, Activo)
VALUES (1, 1, N'Pregunta 1', 1, 1), (2, 1, N'Pregunta 2', 1, 1), (3, 1, N'Pregunta 3', 2, 1), (4, 1, N'Retirada', 1, 0);
SET IDENTITY_INSERT dbo.PreguntasPretriaje OFF;

SET IDENTITY_INSERT dbo.OpcionesPreguntaPretriaje ON;
INSERT INTO dbo.OpcionesPreguntaPretriaje (IdOpcion, IdPregunta, Texto, EsGlobal, Activo)
VALUES (1, NULL, N'Sí', 1, 1), (2, NULL, N'No', 1, 1), (3, 3, N'Opción A', 0, 1), (4, 3, N'Retirada', 0, 0);
SET IDENTITY_INSERT dbo.OpcionesPreguntaPretriaje OFF;

INSERT INTO dbo.DecisionesPretriaje (IdPregunta, IdOpcionEsperada, FinalizaFlujo, IdPreguntaSiguiente, IdPrioridad, EsActivo)
VALUES (1, 1, 1, NULL, 1, 1), (1, 2, 0, 2, NULL, 1), (2, 1, 0, 3, NULL, 1), (2, 2, 1, NULL, 4, 0);
