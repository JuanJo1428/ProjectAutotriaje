import { Component, ElementRef, afterNextRender, input, output, viewChild } from '@angular/core';

/** Ventana sobre la pantalla. Se muestra mientras exista: quien la usa la pone o la quita con @if. */
@Component({
  selector: 'ghips-dialogo',
  template: `
    <dialog #ventana aria-labelledby="titulo-dialogo" (cancel)="alCancelar($event)">
      <h2 id="titulo-dialogo">{{ titulo() }}</h2>
      <ng-content />
    </dialog>
  `,
  styles: `
    dialog {
      width: min(34rem, calc(100vw - 2rem));
      margin: auto;
      padding: 1.75rem;
      border: none;
      border-radius: var(--radio);
      color: var(--texto);
      box-shadow: 0 1.5rem 3rem rgb(6 42 80 / 30%);
    }
    dialog::backdrop {
      background: rgb(9 60 113 / 60%);
    }
    h2 {
      margin: 0 0 1rem;
      color: var(--primario);
      font-size: 1.5rem;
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
