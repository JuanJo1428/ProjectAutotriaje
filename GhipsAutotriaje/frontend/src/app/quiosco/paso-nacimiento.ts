import { Component, computed, inject, signal, viewChild } from '@angular/core';
import { MESES, crearFecha, edad, fechaEnPalabras, hoy } from '../compartido/fechas';
import { Icono } from '../compartido/icono';
import { Registro } from './registro';
import { TecladoNumerico } from './teclado-numerico';

type Parte = 'dia' | 'mes' | 'anio';

const EDAD_MAXIMA = 125;

/** Fecha en tres toques: día, mes por su nombre y año. Un calendario obligaría a retroceder décadas. */
@Component({
  selector: 'ghips-paso-nacimiento',
  imports: [Icono, TecladoNumerico],
  templateUrl: './paso-nacimiento.html',
  styleUrl: './paso-nacimiento.css',
  host: { class: 'con-teclado', '(document:keydown)': 'alPresionar($event)' },
})
export class PasoNacimiento {
  private readonly registro = inject(Registro);
  private readonly teclado = viewChild(TecladoNumerico);
  private readonly inicial = this.registro.datos().fechaNacimiento?.split('-').map(Number);

  protected readonly meses = MESES;
  protected readonly dia = signal(this.inicial ? String(this.inicial[2]) : '');
  protected readonly mes = signal(this.inicial?.[1] ?? 0);
  protected readonly anio = signal(this.inicial ? String(this.inicial[0]) : '');
  protected readonly parte = signal<Parte>('dia');
  protected readonly error = signal('');

  private readonly fecha = computed(() =>
    this.dia() && this.mes() && this.anio().length === 4
      ? crearFecha(Number(this.dia()), this.mes(), Number(this.anio()))
      : null,
  );

  protected readonly resumen = computed(() => {
    const fecha = this.fecha();
    if (!fecha || this.problema()) {
      return '';
    }
    const anios = edad(fecha, hoy());
    return `${fechaEnPalabras(fecha)} (${anios} ${anios === 1 ? 'año' : 'años'})`;
  });

  protected cambiarDia(valor: string): void {
    const agrega = valor.length > this.dia().length;
    this.dia.set(valor);
    this.error.set('');
    // Con 4 a 9 ya no cabe otro número: pasa solo al mes.
    if (agrega && (valor.length === 2 || Number(valor) > 3)) {
      this.seguirDelDia();
    }
  }

  private seguirDelDia(): void {
    const dia = Number(this.dia());
    if (dia < 1 || dia > 31) {
      this.error.set('El día debe ser un número de 1 a 31.');
      this.dia.set('');
      return;
    }
    this.ir('mes');
  }

  protected elegirMes(mes: number): void {
    this.mes.set(mes);
    this.ir('anio');
  }

  protected cambiarAnio(valor: string): void {
    this.anio.set(valor);
    this.error.set(valor.length === 4 ? this.problema() : '');
  }

  protected ir(parte: Parte): void {
    this.error.set('');
    this.parte.set(parte);
  }

  protected alPresionar(evento: KeyboardEvent): void {
    if (/^\d$/.test(evento.key)) {
      this.teclado()?.escribir(evento.key);
    } else if (evento.key === 'Backspace') {
      this.teclado()?.borrar();
    }
  }

  /** Sigue con la parte que falte; con las tres listas, pasa al siguiente paso. */
  continuar(): void {
    if (this.parte() === 'dia') {
      this.seguirDelDia();
      return;
    }
    if (this.parte() === 'mes' && this.mes()) {
      this.ir('anio');
      return;
    }
    const problema = this.problema();
    if (problema) {
      this.error.set(problema);
      return;
    }
    this.registro.completarDatos({ fechaNacimiento: this.fecha()! });
  }

  private problema(): string {
    if (!this.dia() || !this.mes() || this.anio().length < 4) {
      return 'Complete el día, el mes y el año. El año lleva cuatro números, por ejemplo 1965.';
    }
    const fecha = this.fecha();
    if (!fecha) {
      return `${MESES[this.mes() - 1]} de ${this.anio()} no tiene día ${this.dia()}. Revise la fecha.`;
    }
    if (fecha >= hoy() || edad(fecha, hoy()) > EDAD_MAXIMA) {
      return 'Revise el año de nacimiento.';
    }
    return '';
  }
}
