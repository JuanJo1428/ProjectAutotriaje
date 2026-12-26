import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { Hora } from '../compartido/hora';
import { Icono } from '../compartido/icono';
import { Pie } from '../compartido/pie';
import { mensajeDeError } from '../nucleo/errores';
import { inicioDe } from '../nucleo/permisos';
import { Sesion } from '../nucleo/sesion';

const REINTENTO_MS = 5000;

@Component({
  selector: 'ghips-ingresar',
  imports: [FormsModule, Hora, Icono, Pie],
  templateUrl: './ingresar.html',
  styleUrl: './ingresar.css',
})
export class Ingresar {
  private readonly sesion = inject(Sesion);
  private readonly router = inject(Router);
  private reintento?: ReturnType<typeof setTimeout>;

  protected readonly nombreUsuario = signal('');
  protected readonly clave = signal('');
  protected readonly claveVisible = signal(false);
  protected readonly enviando = signal(false);
  protected readonly error = signal('');

  constructor() {
    void this.recuperar();
    inject(DestroyRef).onDestroy(() => clearTimeout(this.reintento));
  }

  protected async ingresar(): Promise<void> {
    if (!this.nombreUsuario().trim() || !this.clave()) {
      this.error.set('Escriba su usuario y su contraseña.');
      return;
    }

    this.enviando.set(true);
    this.error.set('');
    try {
      await this.sesion.iniciar(this.nombreUsuario().trim(), this.clave());
      await this.entrar();
    } catch (error) {
      this.error.set(mensajeDeError(error));
      this.clave.set('');
    } finally {
      this.enviando.set(false);
    }
  }

  /**
   * Un quiosco puede llegar aquí solo porque el servidor se reinició. Su sesión sigue sirviendo,
   * así que se reintenta hasta tener conexión, sin que nadie tenga que ir a ingresar de nuevo.
   */
  private async recuperar(): Promise<void> {
    try {
      if (await this.sesion.recuperar()) {
        await this.entrar();
      } else {
        this.error.set('');
      }
    } catch (error) {
      this.error.set(mensajeDeError(error));
      this.reintento = setTimeout(() => void this.recuperar(), REINTENTO_MS);
    }
  }

  private async entrar(): Promise<void> {
    await this.router.navigateByUrl(inicioDe(this.sesion.usuario()!.rol));
  }
}
