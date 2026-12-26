// Lo que envía y recibe la API. Los nombres son los mismos del backend.

export type Rol = 'Quiosco' | 'Personal' | 'Administrador';

export interface SesionActual {
  nombreUsuario: string;
  nombreCompleto: string;
  rol: Rol;
}

export interface TipoDocumento {
  idTipoDocumento: number;
  nombre: string;
  descripcion: string;
  longitudMinima: number | null;
  longitudMaxima: number | null;
}

export interface Genero {
  idGenero: number;
  descripcion: string;
}

export interface DatosPaciente {
  idTipoDocumento: number;
  nroDocumento: string;
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  idGenero: number;
  /** AAAA-MM-DD */
  fechaNacimiento: string;
}

export interface Paciente extends DatosPaciente {
  idPaciente: number;
}

export interface PacienteGuardado {
  paciente: Paciente;
  preguntarMaternidad: boolean;
  atencionPendiente: { idAtencion: number; autotriajeTerminado: boolean } | null;
}

export interface DatosLlegada {
  idPaciente: number;
  condicionMaternidad: boolean;
  condicionMental: boolean;
  condicionOncologica: boolean;
}

export type MotivoPriorizacion = 'GrupoEtario' | 'Maternidad' | 'SaludMental' | 'Oncologica';

export interface PacienteEnEspera {
  idAtencion: number;
  nombreCompleto: string;
  tipoDocumento: string;
  nroDocumento: string;
  edad: number;
  fechaRegistro: string;
  minutosEspera: number;
  autotriajeTerminado: boolean;
  nivelPrioridad: number | null;
  motivosPriorizacion: MotivoPriorizacion[];
}

export interface DetalleAtencion {
  motivoConsulta: string | null;
  sintomaPredominante: string | null;
  respuestas: { pregunta: string; respuesta: string }[];
}

export interface Usuario {
  idUsuario: number;
  nombreUsuario: string;
  nombreCompleto: string;
  rol: Rol;
  activo: boolean;
  bloqueado: boolean;
  ultimoAccesoUtc: string | null;
}
