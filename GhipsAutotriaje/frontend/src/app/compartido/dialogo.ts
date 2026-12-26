import { Component, ElementRef, afterNextRender, input, output, viewChild } from '@angular/core';

/** Ventana sobre la pantalla. Se muestra mientras exista: quien la usa la pone o la quita con @if. */
@Component({
  selector: 'ghips-dialogo',
  template: `
    <dialog #ventana aria-labelledby="titulo-dialogo" (cancel)="alCancelar($event)">
      <h2 id="titulo-dialogo">{{ titulo() }}</h2>
      <div class="contenido"><ng-content /></div>
    </dialog>
  `,
  styles: `
    dialog {
      width: min(37.5rem, calc(100vw - 2rem));
      max-height: 85dvh;
      margin: auto;
      border: none;
      border-radius: var(--radio);
      color: var(--primario);
      box-shadow: 0 20px 25px -5px rgb(0 0 0 / 15%);
    }
    dialog::backdrop {
      background: rgb(9 60 113 / 60%);
      backdrop-filter: blur(4px);
    }
    h2 {
      position: sticky;
      top: 0;
      padding: 1.1rem 1.5rem;
      background: var(--primario);
      color: var(--superficie);
      font-size: 1.3rem;
    }
    .contenido {
      padding: 1.5rem;
    }
  `,
})
export class Dialogo {
  readonly titulo = input.required<string>();
  readonly cerrar = output<void>();
  private readonly ventana = viewChild.required<ElementRef<HTMLDialogElement>>('ventana');

  constructor() {
    afterNextRender(() => this.ventana().nativeElement.showModal());
  }

  protected alCancelar(evento: Event): void {
    evento.preventDefault();
    this.cerrar.emit();
  }
}
