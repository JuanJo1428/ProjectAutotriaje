import { Component, inject, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Dialogo } from '../compartido/dialogo';
import { Icono } from '../compartido/icono';
import { Api } from '../nucleo/api';
import { mensajeDeError } from '../nucleo/errores';

@Component({
  selector: 'ghips-cambiar-clave',
  imports: [Dialogo, FormsModule, Icono],
  template: `
    <ghips-dialogo titulo="Cambiar mi contraseña" (cerrar)="cerrar.emit()">
      @if (cambiada()) {
        <p role="status">Su contraseña cambió. Las sesiones en otros equipos se cerraron.</p>
        <div class="acciones">
          <button type="button" class="boton boton-principal" (click)="cerrar.emit()">Listo</button>
        </div>
      } @else {
        <form (ngSubmit)="guardar()">
          <div class="campo">
            <label for="actual">Contraseña actual</label>
            <input
              id="actual"
              name="actual"
              type="password"
              autocomplete="current-password"
              required
              [(ngModel)]="actual"
            />
          </div>
          <div class="campo">
            <label for="nueva">Contraseña nueva</label>
            <input
              id="nueva"
              name="nueva"
              type="password"
              autocomplete="new-password"
              required
              [(ngModel)]="nueva"
            />
            <small>Mínimo 12 caracteres. Una frase de varias palabras funciona bien.</small>
          </div>
          <div class="campo">
            <label for="repetida">Repita la contraseña nueva</label>
            <input
              id="repetida"
              name="repetida"
              type="password"
              autocomplete="new-password"
              required
              [(ngModel)]="repetida"
            />
          </div>
          <div role="alert">
            @if (error()) {
              <p class="aviso-error"><ghips-icono nombre="alerta" />{{ error() }}</p>
            }
          </div>
          <div class="acciones">
            <button type="button" class="boton" (click)="cerrar.emit()">Cancelar</button>
            <button class="boton boton-principal" [disabled]="enviando()">Cambiar</button>
          </div>
        </form>
      }
    </ghips-dialogo>
  `,
  styleUrl: './formulario.css',
})
export class CambiarClave {
  private readonly api = inject(Api);
  readonly cerrar = output<void>();

  protected readonly actual = signal('');
  protected readonly nueva = signal('');
  protected readonly repetida = signal('');
  protected readonly error = signal('');
  protected readonly enviando = signal(false);
  protected readonly cambiada = signal(false);

  protected async guardar(): Promise<void> {
    if (this.nueva() !== this.repetida()) {
      this.error.set('Las dos contraseñas nuevas no son iguales.');
      return;
    }

    this.enviando.set(true);
    this.error.set('');
    try {
      await this.api.cambiarClave(this.actual(), this.nueva());
      this.cambiada.set(true);
    } catch (error) {
      this.error.set(mensajeDeError(error));
    } finally {
      this.enviando.set(false);
    }
  }
}
