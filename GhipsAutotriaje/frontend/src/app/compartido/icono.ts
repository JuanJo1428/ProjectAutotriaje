import { Component, computed, input } from '@angular/core';
import { NombreIcono, TRAZOS } from './trazos';

/** Ícono decorativo: siempre va junto a un texto, así que los lectores de pantalla lo ignoran. */
@Component({
  selector: 'ghips-icono',
  template: `<svg viewBox="0 0 24 24" aria-hidden="true"><path [attr.d]="trazo()" /></svg>`,
  styles: `
    :host {
      display: inline-flex;
      flex-shrink: 0;
    }
    svg {
      width: 1.35em;
      height: 1.35em;
      fill: none;
      stroke: currentColor;
      stroke-width: 2;
      stroke-linecap: round;
      stroke-linejoin: round;
    }
  `,
})
export class Icono {
  readonly nombre = input.required<NombreIcono>();
  protected readonly trazo = computed(() => TRAZOS[this.nombre()]);
}
