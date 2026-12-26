import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Api } from './api';
import { SesionActual } from './modelos';

/** Quién está usando este equipo. */
@Injectable({ providedIn: 'root' })
export class Sesion {
  private readonly api = inject(Api);
  private readonly actual = signal<SesionActual | null>(null);

  readonly usuario = this.actual.asReadonly();

  /** Pregunta a la API si ya hay una sesión abierta. Falla solo si no hay conexión. */
  async recuperar(): Promise<SesionActual | null> {
    if (!this.actual()) {
      try {
        this.actual.set(await this.api.consultarSesion());
      } catch (error) {
        if (!(error instanceof HttpErrorResponse && error.status === 401)) {
          throw error;
        }
      }
    }
    return this.actual();
  }

  async iniciar(nombreUsuario: string, clave: string): Promise<void> {
    this.actual.set(await this.api.iniciarSesion(nombreUsuario, clave));
  }

  async cerrar(): Promise<void> {
    await this.api.cerrarSesion();
    this.olvidar();
  }

  olvidar(): void {
    this.actual.set(null);
  }
}
