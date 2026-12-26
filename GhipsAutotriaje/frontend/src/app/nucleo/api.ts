import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import {
  DatosLlegada,
  DatosPaciente,
  DetalleAtencion,
  Genero,
  Paciente,
  PacienteEnEspera,
  PacienteGuardado,
  Rol,
  SesionActual,
  TipoDocumento,
  Usuario,
} from './modelos';

/** Todas las llamadas a la API. La sesión viaja sola en una cookie. */
@Injectable({ providedIn: 'root' })
export class Api {
  private readonly http = inject(HttpClient);

  readonly consultarSesion = () => this.get<SesionActual>('sesion');
  readonly iniciarSesion = (nombreUsuario: string, clave: string) =>
    this.post<SesionActual>('sesion', { nombreUsuario, clave });
  readonly cerrarSesion = () => firstValueFrom(this.http.delete<void>('/api/v1/sesion'));
  readonly cambiarClave = (claveActual: string, claveNueva: string) =>
    this.put<void>('sesion/clave', { claveActual, claveNueva });

  readonly listarTiposDocumento = () => this.get<TipoDocumento[]>('catalogos/tipos-documento');
  readonly listarGeneros = () => this.get<Genero[]>('catalogos/generos');

  readonly consultarPaciente = (idTipoDocumento: number, nroDocumento: string) =>
    this.post<{ paciente: Paciente | null }>('pacientes/consulta', {
      idTipoDocumento,
      nroDocumento,
    });
  readonly leerCedula = (lectura: string) =>
    this.post<DatosPaciente>('pacientes/cedula-escaneada', { lectura });
  readonly guardarPaciente = (datos: DatosPaciente) =>
    this.post<PacienteGuardado>('pacientes', datos);
  readonly registrarLlegada = (datos: DatosLlegada) => this.post<void>('atenciones', datos);

  readonly listarSalaEspera = () => this.get<PacienteEnEspera[]>('sala-espera');
  readonly consultarAtencion = (idAtencion: number) =>
    this.get<DetalleAtencion>(`sala-espera/${idAtencion}`);

  readonly listarUsuarios = () => this.get<Usuario[]>('usuarios');
  readonly crearUsuario = (datos: {
    nombreUsuario: string;
    nombreCompleto: string;
    clave: string;
    rol: Rol;
  }) => this.post<Usuario>('usuarios', datos);
  readonly actualizarUsuario = (
    idUsuario: number,
    datos: { nombreCompleto: string; rol: Rol; activo: boolean },
  ) => this.put<Usuario>(`usuarios/${idUsuario}`, datos);
  readonly restablecerClave = (idUsuario: number, clave: string) =>
    this.put<Usuario>(`usuarios/${idUsuario}/clave`, { clave });

  private get<T>(ruta: string): Promise<T> {
    return firstValueFrom(this.http.get<T>(`/api/v1/${ruta}`));
  }

  private post<T>(ruta: string, cuerpo: unknown): Promise<T> {
    return firstValueFrom(this.http.post<T>(`/api/v1/${ruta}`, cuerpo));
  }

  private put<T>(ruta: string, cuerpo: unknown): Promise<T> {
    return firstValueFrom(this.http.put<T>(`/api/v1/${ruta}`, cuerpo));
  }
}
