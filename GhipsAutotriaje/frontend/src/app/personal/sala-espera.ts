import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { duracion } from '../compartido/fechas';
import { Dialogo } from '../compartido/dialogo';
import { Icono } from '../compartido/icono';
import { NombreIcono } from '../compartido/trazos';
import { Api } from '../nucleo/api';
import { mensajeDeError } from '../nucleo/errores';
import { DetalleAtencion, MotivoPriorizacion, PacienteEnEspera } from '../nucleo/modelos';

const ACTUALIZAR_CADA_MS = 15_000;

const MOTIVOS: Record<MotivoPriorizacion, string> = {
  GrupoEtario: 'Edad',
  Maternidad: 'Maternidad',
  SaludMental: 'Salud mental',
  Oncologica: 'Oncológica',
};

type Filtro = 'todos' | 'priorizados' | 'sin-triaje' | number;

/** El orden de la lista es una regla del hospital y lo define la API: aquí solo se filtra. */
@Component({
  selector: 'ghips-sala-espera',
  imports: [Dialogo, FormsModule, Icono],
  templateUrl: './sala-espera.html',
  styleUrl: './sala-espera.css',
})
export class SalaEspera {
  private readonly api = inject(Api);

  protected readonly romanos = ['', 'I', 'II', 'III', 'IV', 'V'];
  protected readonly duracion = duracion;

  protected readonly pacientes = signal<PacienteEnEspera[] | null>(null);
  protected readonly error = signal('');
  protected readonly actualizado = signal('');
  protected readonly texto = signal('');
  protected readonly filtro = signal<Filtro>('todos');

  protected readonly filtros = computed(() => {
    const todos = this.pacientes() ?? [];
    const contar = (id: Filtro) => todos.filter((p) => cumple(p, id)).length;
    const niveles = [1, 2, 3, 4, 5]
      .map((n) => ({ id: n as Filtro, texto: `Nivel ${this.romanos[n]}`, cantidad: contar(n) }))
      .filter((f) => f.cantidad > 0 || f.id === this.filtro());

    return [
      { id: 'todos' as Filtro, texto: 'Todos', cantidad: todos.length },
      { id: 'priorizados' as Filtro, texto: 'Priorizados', cantidad: contar('priorizados') },
      ...niveles,
      { id: 'sin-triaje' as Filtro, texto: 'Sin autotriaje', cantidad: contar('sin-triaje') },
    ];
  });

  protected readonly visibles = computed(() => {
    const buscado = normalizar(this.texto());
    return (this.pacientes() ?? [])
      .map((paciente, i) => ({ paciente, puesto: i + 1 }))
      .filter(
        ({ paciente: p }) =>
          cumple(p, this.filtro()) &&
          normalizar(`${p.nombreCompleto} ${p.tipoDocumento} ${p.nroDocumento}`).includes(buscado),
      );
  });

  protected readonly seleccionado = signal<PacienteEnEspera | null>(null);
  protected readonly detalle = signal<DetalleAtencion | null>(null);
  protected readonly errorDetalle = signal('');

  constructor() {
    void this.actualizar();
    const reloj = setInterval(() => void this.actualizar(), ACTUALIZAR_CADA_MS);
    inject(DestroyRef).onDestroy(() => clearInterval(reloj));
  }

  protected async actualizar(): Promise<void> {
    try {
      this.pacientes.set(await this.api.listarSalaEspera());
      this.actualizado.set(
        new Date().toLocaleTimeString('es-CO', {
          hour: 'numeric',
          minute: '2-digit',
          second: '2-digit',
        }),
      );
      this.error.set('');
    } catch (error) {
      this.error.set(mensajeDeError(error));
    }
  }

  protected async abrir(paciente: PacienteEnEspera): Promise<void> {
    if (!paciente.autotriajeTerminado) {
      return;
    }

    this.seleccionado.set(paciente);
    this.detalle.set(null);
    this.errorDetalle.set('');
    const sigueAbierto = () => this.seleccionado()?.idAtencion === paciente.idAtencion;
    try {
      const detalle = await this.api.consultarAtencion(paciente.idAtencion);
      if (sigueAbierto()) {
        this.detalle.set(detalle);
      }
    } catch (error) {
      if (sigueAbierto()) {
        this.errorDetalle.set(mensajeDeError(error));
      }
    }
  }

  /** El mismo ícono de la aplicación anterior: la primera condición que tenga el paciente. */
  protected icono(paciente: PacienteEnEspera): NombreIcono {
    const tiene = (motivo: MotivoPriorizacion) => paciente.motivosPriorizacion.includes(motivo);

    if (!paciente.autotriajeTerminado) {
      return 'reloj';
    }
    if (tiene('Maternidad')) {
      return 'maternidad';
    }
    if (tiene('SaludMental')) {
      return 'salud-mental';
    }
    return tiene('Oncologica') ? 'oncologica' : 'terminado';
  }

  protected motivos(paciente: PacienteEnEspera): string {
    return paciente.motivosPriorizacion.map((m) => MOTIVOS[m]).join(' · ');
  }

  protected hora(fecha: string): string {
    return new Date(fecha).toLocaleTimeString('es-CO', { hour: 'numeric', minute: '2-digit' });
  }
}

function cumple(paciente: PacienteEnEspera, filtro: Filtro): boolean {
  switch (filtro) {
    case 'todos':
      return true;
    case 'priorizados':
      return paciente.motivosPriorizacion.length > 0;
    case 'sin-triaje':
      return !paciente.autotriajeTerminado;
    default:
      return paciente.nivelPrioridad === filtro;
  }
}

/** Para buscar sin importar tildes ni mayúsculas. */
function normalizar(texto: string): string {
  return texto
    .normalize('NFD')
    .replace(/\p{Diacritic}/gu, '')
    .toLowerCase()
    .trim();
}
