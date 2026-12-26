-- Personas y equipos que pueden usar el sistema. La aplicación anterior no tenía inicio de sesión.
CREATE TABLE dbo.UsuariosAutotriaje
(
    IdUsuario           INT IDENTITY(1, 1) NOT NULL,
    NombreUsuario       NVARCHAR(50)       NOT NULL,
    NombreCompleto      NVARCHAR(100)      NOT NULL,
    ClaveHash           NVARCHAR(200)      NOT NULL,
    Rol                 NVARCHAR(20)       NOT NULL,
    Activo              BIT                NOT NULL CONSTRAINT DF_UsuariosAutotriaje_Activo DEFAULT (1),
    -- Cambia con la contraseña, el rol o el estado. Las sesiones con un sello anterior dejan de servir.
    Sello               UNIQUEIDENTIFIER   NOT NULL CONSTRAINT DF_UsuariosAutotriaje_Sello DEFAULT (NEWID()),
    IntentosFallidos    INT                NOT NULL CONSTRAINT DF_UsuariosAutotriaje_Intentos DEFAULT (0),
    BloqueadoHastaUtc   DATETIME2(0)       NULL,
    FechaCreacionUtc    DATETIME2(0)       NOT NULL,
    UltimoAccesoUtc     DATETIME2(0)       NULL,
    CONSTRAINT PK_UsuariosAutotriaje PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_UsuariosAutotriaje_NombreUsuario UNIQUE (NombreUsuario),
    CONSTRAINT CK_UsuariosAutotriaje_Rol CHECK (Rol IN (N'Quiosco', N'Personal', N'Administrador'))
);
GO
