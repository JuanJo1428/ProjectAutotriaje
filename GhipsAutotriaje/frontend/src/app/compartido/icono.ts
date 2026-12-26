import { Component, computed, input } from '@angular/core';
import { NombreIcono, TRAZOS } from './trazos';

/** Ícono decorativo: siempre va junto a un texto, así que los lectores de pantalla lo ignoran. */
@Component({
  selector: 'ghips-icono',
  template: `
    <svg [attr.viewBox]="'0 0 ' + trazo()[0] + ' 512'" aria-hidden="true">
      <path [attr.d]="trazo()[1]" />
    </svg>
  `,
  styles: `
    :host {
      display: inline-flex;
      flex-shrink: 0;
    }
    svg {
      height: 1em;
      fill: currentColor;
    }
  `,
})
export class Icono {
  readonly nombre = input.required<NombreIcono>();
  protected readonly trazo = computed(() => TRAZOS[this.nombre()]);
}
