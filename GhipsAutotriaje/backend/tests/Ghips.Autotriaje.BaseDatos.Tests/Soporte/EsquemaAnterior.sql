-- Esquema de la aplicación anterior, generado por Entity Framework 6 a partir de ProjectData/Entities.
-- Representa la base de un cliente que ya usa ese sistema. No editar.

create table [dbo].[DecisionesPretriaje] (
    [IdDecision] [int] not null identity,
    [IdPregunta] [int] not null,
    [IdOpcionEsperada] [int] not null,
    [FinalizaFlujo] [bit] not null,
    [IdPreguntaSiguiente] [int] null,
    [IdPrioridad] [int] null,
    [EsActivo] [bit] not null,
    primary key ([IdDecision])
);
create table [dbo].[FlujosPretriaje] (
    [IdFlujo] [int] not null identity,
    [Nombre] [nvarchar](max) not null,
    [Descripcion] [nvarchar](max) null,
    [Codigo] [nvarchar](max) null,
    [Activo] [bit] not null,
    primary key ([IdFlujo])
);
create table [dbo].[OpcionesGenero] (
    [IdGenero] [int] not null identity,
    [Descripcion] [nvarchar](max) not null,
    [Activo] [bit] not null,
    primary key ([IdGenero])
);
create table [dbo].[OpcionesPreguntaPretriaje] (
    [IdOpcion] [int] not null identity,
    [IdPregunta] [int] null,
    [Texto] [nvarchar](100) not null,
    [EsGlobal] [bit] not null,
    [Activo] [bit] not null,
    primary key ([IdOpcion])
);
create table [dbo].[Pacientes] (
    [IdPaciente] [int] not null identity,
    [IdTipoDocumento] [int] not null,
    [NroDocumento] [nvarchar](20) not null,
    [PrimerNombre] [nvarchar](max) not null,
    [SegundoNombre] [nvarchar](max) null,
    [PrimerApellido] [nvarchar](max) not null,
    [SegundoApellido] [nvarchar](max) null,
    [IdGenero] [int] not null,
    [FechaNacimiento] [datetime] not null,
    [Activo] [bit] not null,
    [FechaCreacion] [datetime] not null,
    [FechaActualizacion] [datetime] null,
    primary key ([IdPaciente])
);
create table [dbo].[PreguntasPretriaje] (
    [IdPregunta] [int] not null identity,
    [IdFlujo] [int] not null,
    [TextoPregunta] [nvarchar](max) not null,
    [TipoRespuesta] [int] not null,
    [Activo] [bit] not null,
    primary key ([IdPregunta])
);
create table [dbo].[PrioridadesPretriaje] (
    [IdPrioridad] [int] not null identity,
    [NivelPrioridad] [int] not null,
    [Color] [nvarchar](max) not null,
    [Descripcion] [nvarchar](max) not null,
    [TiempoMaximoAtencion] [int] null,
    [Activo] [bit] not null,
    primary key ([IdPrioridad])
);
create table [dbo].[RegistrosAtencion] (
    [IdAtencion] [int] not null identity,
    [IdPaciente] [int] not null,
    [FechaRegistro] [datetime] not null,
    [EdadPaciente] [int] not null,
    [CondicionMaternidad] [bit] not null,
    [CondicionMental] [bit] not null,
    [CondicionOncologica] [bit] not null,
    [AutotriajeIniciado] [bit] not null,
    [MotivoConsulta] [nvarchar](max) null,
    [IdPrioridad] [int] null,
    [IdFlujoClinico] [int] null,
    [Atendido] [bit] not null,
    [Activo] [bit] not null,
    [FechaActualizacion] [datetime] null,
    primary key ([IdAtencion])
);
create table [dbo].[RespuestasPreguntasPretriaje] (
    [IdRespuesta] [int] not null identity,
    [IdAtencion] [int] not null,
    [IdPregunta] [int] not null,
    [IdOpcionSeleccionada] [int] not null,
    [Activo] [bit] not null,
    primary key ([IdRespuesta])
);
create table [dbo].[TiposDocumento] (
    [IdTipoDocumento] [int] not null identity,
    [Codigo] [int] not null,
    [Nombre] [nvarchar](5) not null,
    [Descripcion] [nvarchar](50) not null,
    [Activo] [bit] not null,
    [MinLength] [int] null,
    [MaxLength] [int] null,
    primary key ([IdTipoDocumento])
);
alter table [dbo].[DecisionesPretriaje] add constraint [DecisionPretriaje_OpcionEsperada] foreign key ([IdOpcionEsperada]) references [dbo].[OpcionesPreguntaPretriaje]([IdOpcion]) on delete cascade;
alter table [dbo].[DecisionesPretriaje] add constraint [DecisionPretriaje_PreguntaSiguiente] foreign key ([IdPreguntaSiguiente]) references [dbo].[PreguntasPretriaje]([IdPregunta]);
alter table [dbo].[DecisionesPretriaje] add constraint [DecisionPretriaje_Prioridad] foreign key ([IdPrioridad]) references [dbo].[PrioridadesPretriaje]([IdPrioridad]);
alter table [dbo].[PreguntasPretriaje] add constraint [FlujoPretriaje_Preguntas] foreign key ([IdFlujo]) references [dbo].[FlujosPretriaje]([IdFlujo]) on delete cascade;
alter table [dbo].[Pacientes] add constraint [Paciente_Genero] foreign key ([IdGenero]) references [dbo].[OpcionesGenero]([IdGenero]) on delete cascade;
alter table [dbo].[DecisionesPretriaje] add constraint [PreguntaPretriaje_Decisiones] foreign key ([IdPregunta]) references [dbo].[PreguntasPretriaje]([IdPregunta]) on delete cascade;
alter table [dbo].[OpcionesPreguntaPretriaje] add constraint [PreguntaPretriaje_Opciones] foreign key ([IdPregunta]) references [dbo].[PreguntasPretriaje]([IdPregunta]);
alter table [dbo].[RegistrosAtencion] add constraint [RegistroAtencion_FlujoClinico] foreign key ([IdFlujoClinico]) references [dbo].[FlujosPretriaje]([IdFlujo]);
alter table [dbo].[RegistrosAtencion] add constraint [RegistroAtencion_Paciente] foreign key ([IdPaciente]) references [dbo].[Pacientes]([IdPaciente]) on delete cascade;
alter table [dbo].[RegistrosAtencion] add constraint [RegistroAtencion_Prioridad] foreign key ([IdPrioridad]) references [dbo].[PrioridadesPretriaje]([IdPrioridad]);
alter table [dbo].[RespuestasPreguntasPretriaje] add constraint [RespuestaPreguntaPretriaje_OpcionSeleccionada] foreign key ([IdOpcionSeleccionada]) references [dbo].[OpcionesPreguntaPretriaje]([IdOpcion]) on delete cascade;
alter table [dbo].[RespuestasPreguntasPretriaje] add constraint [RespuestaPreguntaPretriaje_Pregunta] foreign key ([IdPregunta]) references [dbo].[PreguntasPretriaje]([IdPregunta]) on delete cascade;
alter table [dbo].[RespuestasPreguntasPretriaje] add constraint [RespuestaPreguntaPretriaje_Registro] foreign key ([IdAtencion]) references [dbo].[RegistrosAtencion]([IdAtencion]) on delete cascade;
alter table [dbo].[Pacientes] add constraint [TipoDocumento_Pacientes] foreign key ([IdTipoDocumento]) references [dbo].[TiposDocumento]([IdTipoDocumento]) on delete cascade;
