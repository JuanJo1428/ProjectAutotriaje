-- Tablas del sistema, idénticas a las entidades de la aplicación anterior (ProjectData/Entities).
-- Cada tabla se crea solo si no existe: en una base que ya usa la aplicación anterior no se modifica nada.
-- Las relaciones no borran en cascada: eliminar un catálogo nunca debe eliminar pacientes ni atenciones.

IF OBJECT_ID(N'dbo.TiposDocumento', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TiposDocumento
    (
        IdTipoDocumento INT IDENTITY(1, 1) NOT NULL,
        Codigo          INT NOT NULL,
        Nombre          NVARCHAR(5) NOT NULL,
        Descripcion     NVARCHAR(50) NOT NULL,
        Activo          BIT NOT NULL,
        MinLength       INT NULL,
        MaxLength       INT NULL,
        CONSTRAINT PK_TiposDocumento PRIMARY KEY (IdTipoDocumento)
    );
END;
GO

IF OBJECT_ID(N'dbo.OpcionesGenero', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OpcionesGenero
    (
        IdGenero    INT IDENTITY(1, 1) NOT NULL,
        Descripcion NVARCHAR(MAX) NOT NULL,
        Activo      BIT NOT NULL,
        CONSTRAINT PK_OpcionesGenero PRIMARY KEY (IdGenero)
    );
END;
GO

IF OBJECT_ID(N'dbo.Pacientes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Pacientes
    (
        IdPaciente         INT IDENTITY(1, 1) NOT NULL,
        IdTipoDocumento    INT NOT NULL,
        NroDocumento       NVARCHAR(20) NOT NULL,
        PrimerNombre       NVARCHAR(MAX) NOT NULL,
        SegundoNombre      NVARCHAR(MAX) NULL,
        PrimerApellido     NVARCHAR(MAX) NOT NULL,
        SegundoApellido    NVARCHAR(MAX) NULL,
        IdGenero           INT NOT NULL,
        FechaNacimiento    DATETIME NOT NULL,
        Activo             BIT NOT NULL,
        FechaCreacion      DATETIME NOT NULL,
        FechaActualizacion DATETIME NULL,
        CONSTRAINT PK_Pacientes PRIMARY KEY (IdPaciente),
        CONSTRAINT FK_Pacientes_IdTipoDocumento FOREIGN KEY (IdTipoDocumento) REFERENCES dbo.TiposDocumento (IdTipoDocumento),
        CONSTRAINT FK_Pacientes_IdGenero FOREIGN KEY (IdGenero) REFERENCES dbo.OpcionesGenero (IdGenero)
    );
END;
GO

IF OBJECT_ID(N'dbo.FlujosPretriaje', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.FlujosPretriaje
    (
        IdFlujo     INT IDENTITY(1, 1) NOT NULL,
        Nombre      NVARCHAR(MAX) NOT NULL,
        Descripcion NVARCHAR(MAX) NULL,
        Codigo      NVARCHAR(MAX) NULL,
        Activo      BIT NOT NULL,
        CONSTRAINT PK_FlujosPretriaje PRIMARY KEY (IdFlujo)
    );
END;
GO

IF OBJECT_ID(N'dbo.PrioridadesPretriaje', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PrioridadesPretriaje
    (
        IdPrioridad          INT IDENTITY(1, 1) NOT NULL,
        NivelPrioridad       INT NOT NULL,
        Color                NVARCHAR(MAX) NOT NULL,
        Descripcion          NVARCHAR(MAX) NOT NULL,
        TiempoMaximoAtencion INT NULL,
        Activo               BIT NOT NULL,
        CONSTRAINT PK_PrioridadesPretriaje PRIMARY KEY (IdPrioridad)
    );
END;
GO

IF OBJECT_ID(N'dbo.PreguntasPretriaje', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PreguntasPretriaje
    (
        IdPregunta    INT IDENTITY(1, 1) NOT NULL,
        IdFlujo       INT NOT NULL,
        TextoPregunta NVARCHAR(MAX) NOT NULL,
        TipoRespuesta INT NOT NULL,
        Activo        BIT NOT NULL,
        CONSTRAINT PK_PreguntasPretriaje PRIMARY KEY (IdPregunta),
        CONSTRAINT FK_PreguntasPretriaje_IdFlujo FOREIGN KEY (IdFlujo) REFERENCES dbo.FlujosPretriaje (IdFlujo)
    );
END;
GO

IF OBJECT_ID(N'dbo.OpcionesPreguntaPretriaje', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OpcionesPreguntaPretriaje
    (
        IdOpcion   INT IDENTITY(1, 1) NOT NULL,
        IdPregunta INT NULL,
        Texto      NVARCHAR(100) NOT NULL,
        EsGlobal   BIT NOT NULL,
        Activo     BIT NOT NULL,
        CONSTRAINT PK_OpcionesPreguntaPretriaje PRIMARY KEY (IdOpcion),
        CONSTRAINT FK_OpcionesPreguntaPretriaje_IdPregunta FOREIGN KEY (IdPregunta) REFERENCES dbo.PreguntasPretriaje (IdPregunta)
    );
END;
GO

IF OBJECT_ID(N'dbo.DecisionesPretriaje', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DecisionesPretriaje
    (
        IdDecision          INT IDENTITY(1, 1) NOT NULL,
        IdPregunta          INT NOT NULL,
        IdOpcionEsperada    INT NOT NULL,
        FinalizaFlujo       BIT NOT NULL,
        IdPreguntaSiguiente INT NULL,
        IdPrioridad         INT NULL,
        EsActivo            BIT NOT NULL,
        CONSTRAINT PK_DecisionesPretriaje PRIMARY KEY (IdDecision),
        CONSTRAINT FK_DecisionesPretriaje_IdPregunta FOREIGN KEY (IdPregunta) REFERENCES dbo.PreguntasPretriaje (IdPregunta),
        CONSTRAINT FK_DecisionesPretriaje_IdOpcionEsperada FOREIGN KEY (IdOpcionEsperada) REFERENCES dbo.OpcionesPreguntaPretriaje (IdOpcion),
        CONSTRAINT FK_DecisionesPretriaje_IdPreguntaSiguiente FOREIGN KEY (IdPreguntaSiguiente) REFERENCES dbo.PreguntasPretriaje (IdPregunta),
        CONSTRAINT FK_DecisionesPretriaje_IdPrioridad FOREIGN KEY (IdPrioridad) REFERENCES dbo.PrioridadesPretriaje (IdPrioridad)
    );
END;
GO

IF OBJECT_ID(N'dbo.RegistrosAtencion', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RegistrosAtencion
    (
        IdAtencion          INT IDENTITY(1, 1) NOT NULL,
        IdPaciente          INT NOT NULL,
        FechaRegistro       DATETIME NOT NULL,
        EdadPaciente        INT NOT NULL,
        CondicionMaternidad BIT NOT NULL,
        CondicionMental     BIT NOT NULL,
        CondicionOncologica BIT NOT NULL,
        AutotriajeIniciado  BIT NOT NULL,
        MotivoConsulta      NVARCHAR(MAX) NULL,
        IdPrioridad         INT NULL,
        IdFlujoClinico      INT NULL,
        Atendido            BIT NOT NULL,
        Activo              BIT NOT NULL,
        FechaActualizacion  DATETIME NULL,
        CONSTRAINT PK_RegistrosAtencion PRIMARY KEY (IdAtencion),
        CONSTRAINT FK_RegistrosAtencion_IdPaciente FOREIGN KEY (IdPaciente) REFERENCES dbo.Pacientes (IdPaciente),
        CONSTRAINT FK_RegistrosAtencion_IdPrioridad FOREIGN KEY (IdPrioridad) REFERENCES dbo.PrioridadesPretriaje (IdPrioridad),
        CONSTRAINT FK_RegistrosAtencion_IdFlujoClinico FOREIGN KEY (IdFlujoClinico) REFERENCES dbo.FlujosPretriaje (IdFlujo)
    );
END;
GO

IF OBJECT_ID(N'dbo.RespuestasPreguntasPretriaje', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RespuestasPreguntasPretriaje
    (
        IdRespuesta          INT IDENTITY(1, 1) NOT NULL,
        IdAtencion           INT NOT NULL,
        IdPregunta           INT NOT NULL,
        IdOpcionSeleccionada INT NOT NULL,
        Activo               BIT NOT NULL,
        CONSTRAINT PK_RespuestasPreguntasPretriaje PRIMARY KEY (IdRespuesta),
        CONSTRAINT FK_RespuestasPreguntasPretriaje_IdAtencion FOREIGN KEY (IdAtencion) REFERENCES dbo.RegistrosAtencion (IdAtencion),
        CONSTRAINT FK_RespuestasPreguntasPretriaje_IdPregunta FOREIGN KEY (IdPregunta) REFERENCES dbo.PreguntasPretriaje (IdPregunta),
        CONSTRAINT FK_RespuestasPreguntasPretriaje_IdOpcionSeleccionada FOREIGN KEY (IdOpcionSeleccionada) REFERENCES dbo.OpcionesPreguntaPretriaje (IdOpcion)
    );
END;
GO
