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
      <ghips-icono nombre="borrar" /><span class="solo-lector">Borrar</span>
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
      display: grid;
      place-items: center;
      min-height: 3rem;
      border: 2px solid #e2e8f0;
      border-radius: var(--radio);
      background: var(--superficie);
      box-shadow: 0 4px 6px rgb(0 0 0 / 4%);
      font-size: 1.6rem;
      font-weight: 700;
      transition:
        background-color 0.1s,
        transform 0.1s;
    }
    button:active:not(:disabled) {
      background: #e2e8f0;
      transform: scale(0.95);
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
