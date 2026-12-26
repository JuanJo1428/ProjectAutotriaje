import { DestroyRef, Injectable, computed, inject, signal } from '@angular/core';

export const SEGUNDOS_SIN_USO = 90;
export const SEGUNDOS_AVISO = 20;

/** Si alguien se va a mitad del registro, avisa y luego borra todo para que no lo vea la persona siguiente. */
@Injectable()
export class Inactividad {
  private readonly restantes = signal(Infinity);
  private alVencer = () => {};
  private reloj?: ReturnType<typeof setInterval>;

  /** Segundos que faltan para borrar, o 0 si todavía no hay que avisar. */
  readonly aviso = computed(() => (this.restantes() <= SEGUNDOS_AVISO ? this.restantes() : 0));

  constructor() {
    inject(DestroyRef).onDestroy(() => this.detener());
  }

  /** Empieza a contar desde cero. */
  vigilar(alVencer: () => void): void {
    this.detener();
    this.alVencer = alVencer;
    this.seguir();
    this.reloj = setInterval(() => {
      this.restantes.update((s) => s - 1);
      if (this.restantes() <= 0) {
        this.detener();
        this.alVencer();
      }
    }, 1000);
  }

  /** La persona sigue ahí. */
  seguir(): void {
    this.restantes.set(SEGUNDOS_SIN_USO + SEGUNDOS_AVISO);
  }

  detener(): void {
    clearInterval(this.reloj);
    this.restantes.set(Infinity);
  }
}
