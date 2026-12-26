import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { Hora } from '../compartido/hora';
import { Icono } from '../compartido/icono';
import { Pie } from '../compartido/pie';
import { Sesion } from '../nucleo/sesion';
import { CambiarClave } from './cambiar-clave';

/** Encabezado y menú de las pantallas del personal. */
@Component({
  selector: 'ghips-marco',
  imports: [CambiarClave, Hora, Icono, Pie, RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './marco.html',
  styleUrl: './marco.css',
})
export class Marco {
  private readonly router = inject(Router);
  private readonly sesion = inject(Sesion);

  protected readonly usuario = this.sesion.usuario;
  protected readonly esAdministrador = computed(() => this.usuario()?.rol === 'Administrador');
  protected readonly cambiandoClave = signal(false);

  protected async salir(): Promise<void> {
    await this.sesion.cerrar().catch(() => undefined);
    await this.router.navigateByUrl('/ingresar');
  }
}
