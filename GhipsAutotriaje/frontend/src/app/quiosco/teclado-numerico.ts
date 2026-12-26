import { Component, input, model } from '@angular/core';
import { Icono } from '../compartido/icono';

@Component({
  selector: 'ghips-teclado-numerico',
  imports: [Icono],
  template: `
    @for (n of ['1', '2', '3', '4', '5', '6', '7', '8', '9']; track n) {
      <button type="button" (click)="escribir(n)">{{ n }}</button>
    }
    <button type="button" class="borrar" [disabled]="!valor()" (click)="borrar()">
      <ghips-icono nombre="borrar" />Borrar
    </button>
    <button type="button" (click)="escribir('0')">0</button>
  `,
  styles: `
    :host {
      display: grid;
      grid-template-columns: repeat(3, 1fr);
      gap: 0.6rem;
      width: 100%;
    }
    button {
      min-height: 3.6rem;
      border: 2px solid var(--borde);
      border-radius: var(--radio);
      background: var(--superficie);
      color: var(--primario);
      font-size: 1.9rem;
      font-weight: 700;
    }
    button:active:not(:disabled) {
      border-color: var(--acento);
      background: #d6f3f1;
    }
    .borrar {
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 0.4rem;
      font-size: 1.1rem;
    }
  `,
})
export class TecladoNumerico {
  readonly valor = model.required<string>();
  readonly maximo = input.required<number>();

  /** Agrega los dígitos de un texto; ignora lo demás y lo que no quepa. */
  escribir(texto: string): void {
    const nuevo = (this.valor() + texto.replace(/\D/g, '')).slice(0, this.maximo());
    this.valor.set(nuevo);
  }

  borrar(): void {
    this.valor.update((v) => v.slice(0, -1));
  }
}
