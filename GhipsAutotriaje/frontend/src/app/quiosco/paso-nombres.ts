import { Component, ElementRef, inject, linkedSignal, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Registro } from './registro';

@Component({
  selector: 'ghips-paso-nombres',
  imports: [FormsModule],
  template: `
    <h1 tabindex="-1" data-voz>¿Cómo se llama?</h1>
    <p class="ayuda" data-voz>Escriba sus nombres y apellidos como aparecen en su documento.</p>

    <form #formulario autocomplete="off" (keydown.enter)="alSiguiente($event)">
      @for (c of campos; track c.id) {
        <div class="campo">
          <label [for]="c.id">
            {{ c.texto }}
            @if (!c.obligatorio) {
              <small>(si tiene)</small>
            }
          </label>
          <input
            [id]="c.id"
            [name]="c.id"
            [ngModel]="valores()[c.id]"
            (ngModelChange)="cambiar(c.id, $event)"
            [attr.aria-invalid]="falta(c.id)"
            [attr.aria-describedby]="falta(c.id) ? c.id + '-error' : null"
            maxlength="100"
            autocomplete="off"
            autocorrect="off"
            autocapitalize="words"
            spellcheck="false"
            [attr.enterkeyhint]="$last ? 'done' : 'next'"
          />
          @if (falta(c.id)) {
            <strong [id]="c.id + '-error'">Escriba su {{ c.texto.toLowerCase() }}</strong>
          }
        </div>
      }
    </form>
  `,
  styles: `
    form {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(max(16rem, 34%), 1fr));
      gap: 1rem 1.5rem;
      width: 100%;
    }
    input {
      min-height: 3.5rem;
      font-size: 1.4rem;
      text-transform: uppercase;
    }
    input[aria-invalid='true'] {
      border-color: var(--error);
    }
    strong {
      color: var(--error);
    }
  `,
})
export class PasoNombres {
  private readonly registro = inject(Registro);
  private readonly formulario = viewChild.required<ElementRef<HTMLFormElement>>('formulario');
  private readonly revisado = signal(false);

  protected readonly campos = [
    { id: 'primerNombre', texto: 'Primer nombre', obligatorio: true },
    { id: 'segundoNombre', texto: 'Segundo nombre', obligatorio: false },
    { id: 'primerApellido', texto: 'Primer apellido', obligatorio: true },
    { id: 'segundoApellido', texto: 'Segundo apellido', obligatorio: false },
  ] as const;

  protected readonly valores = linkedSignal(() => {
    const d = this.registro.datos();
    return {
      primerNombre: d.primerNombre ?? '',
      segundoNombre: d.segundoNombre ?? '',
      primerApellido: d.primerApellido ?? '',
      segundoApellido: d.segundoApellido ?? '',
    };
  });

  protected cambiar(campo: (typeof this.campos)[number]['id'], valor: string): void {
    this.valores.update((v) => ({ ...v, [campo]: valor }));
  }

  protected falta(campo: string): boolean {
    const c = this.campos.find((x) => x.id === campo)!;
    return this.revisado() && c.obligatorio && !this.valores()[c.id].trim();
  }

  /** El botón "Siguiente" del teclado de la tablet pasa al campo que sigue. */
  protected alSiguiente(evento: Event): void {
    evento.preventDefault();
    const entradas = [...this.formulario().nativeElement.querySelectorAll('input')];
    const siguiente = entradas[entradas.indexOf(evento.target as HTMLInputElement) + 1];
    if (siguiente) {
      siguiente.focus();
    } else {
      this.continuar();
    }
  }

  continuar(): void {
    const v = this.valores();
    this.revisado.set(true);
    if (!v.primerNombre.trim() || !v.primerApellido.trim()) {
      return;
    }
    const limpio = (texto: string) => texto.trim().toLocaleUpperCase('es');
    this.registro.completarDatos({
      primerNombre: limpio(v.primerNombre),
      segundoNombre: limpio(v.segundoNombre),
      primerApellido: limpio(v.primerApellido),
      segundoApellido: limpio(v.segundoApellido),
    });
  }
}
