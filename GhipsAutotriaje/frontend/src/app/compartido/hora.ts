import { Component, DestroyRef, inject, signal } from '@angular/core';

@Component({
  selector: 'ghips-hora',
  template: `<time>{{ texto() }}</time>`,
  styles: `
    time {
      font-weight: 600;
      white-space: nowrap;
    }
  `,
})
export class Hora {
  protected readonly texto = signal(this.ahora());

  constructor() {
    const reloj = setInterval(() => this.texto.set(this.ahora()), 1000);
    inject(DestroyRef).onDestroy(() => clearInterval(reloj));
  }

  private ahora(): string {
    return new Date().toLocaleTimeString('es-CO', { hour: 'numeric', minute: '2-digit' });
  }
}
