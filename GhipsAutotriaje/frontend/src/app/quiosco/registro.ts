import { Injectable, computed, inject, signal } from '@angular/core';
import { Api } from '../nucleo/api';
import { mensajeDeError } from '../nucleo/errores';
import { DatosPaciente, Genero, PacienteGuardado, TipoDocumento } from '../nucleo/modelos';

export type Pregunta = 'maternidad' | 'mental' | 'oncologica';

export type Paso =
  | 'inicio'
  | 'documento'
  | 'numero'
  | 'nombres'
  | 'nacimiento'
  | 'genero'
  | 'datos'
  | Pregunta
  | 'confirmar'
  | 'registrado'
  | 'ya-registrado';

type Editables = Omit<DatosPaciente, 'idTipoDocumento' | 'nroDocumento'>;

const SIN_DATOS: Partial<Editables> = {};

/**
 * Registro de llegada de un paciente en el quiosco.
 * Vive solo en memoria y no usa direcciones por paso: con el botón "atrás" del navegador nadie puede
 * ver los datos de la persona anterior.
 */
@Injectable()
export class Registro {
  private readonly api = inject(Api);

  /** Cambia al empezar de nuevo. Una respuesta que llega tarde no debe mostrarse a la persona siguiente. */
  private turno = 0;

  readonly paso = signal<Paso>('inicio');
  readonly ocupado = signal(false);
  readonly error = signal('');

  readonly tiposDocumento = signal<TipoDocumento[]>([]);
  readonly generos = signal<Genero[]>([]);

  readonly tipo = signal<TipoDocumento | null>(null);
  readonly numero = signal('');
  readonly datos = signal<Partial<Editables>>(SIN_DATOS);
  readonly respuestas = signal<Partial<Record<Pregunta, boolean>>>({});
  private readonly escaneado = signal(false);
  private readonly guardado = signal<PacienteGuardado | null>(null);

  readonly preguntas = computed<Pregunta[]>(() =>
    this.guardado()?.preguntarMaternidad
      ? ['maternidad', 'mental', 'oncologica']
      : ['mental', 'oncologica'],
  );

  readonly datosCompletos = computed(() => {
    const { primerNombre, primerApellido, fechaNacimiento, idGenero } = this.datos();
    return !!(primerNombre && primerApellido && fechaNacimiento && idGenero);
  });

  async empezar(): Promise<void> {
    await this.ejecutar(async (vigente) => {
      const [tipos, generos] = await Promise.all([
        this.api.listarTiposDocumento(),
        this.api.listarGeneros(),
      ]);
      if (vigente()) {
        this.tiposDocumento.set(tipos);
        this.generos.set(generos);
        this.ir('documento');
      }
    });
  }

  reiniciar(): void {
    this.turno++;
    this.ocupado.set(false);
    this.olvidarPaciente();
    this.tipo.set(null);
    this.numero.set('');
    this.ir('inicio');
  }

  elegirTipo(tipo: TipoDocumento): void {
    if (tipo !== this.tipo()) {
      this.tipo.set(tipo);
      this.numero.set('');
    }
    this.ir('numero');
  }

  escribirNumero(numero: string): void {
    this.numero.set(numero);
    this.error.set('');
  }

  async buscar(): Promise<void> {
    const tipo = this.tipo()!;
    const numero = this.numero();
    const minimo = tipo.longitudMinima ?? 1;
    if (numero.length < minimo) {
      this.error.set(
        numero
          ? `Faltan números: el documento debe tener al menos ${minimo}. Revise e intente de nuevo.`
          : 'Escriba el número de su documento.',
      );
      return;
    }

    await this.ejecutar(async (vigente) => {
      const { paciente } = await this.api.consultarPaciente(tipo.idTipoDocumento, numero);
      if (vigente()) {
        this.olvidarPaciente();
        this.datos.set(paciente ?? SIN_DATOS);
        this.ir(paciente ? 'datos' : 'nombres');
      }
    });
  }

  async leerCedula(lectura: string): Promise<void> {
    await this.ejecutar(async (vigente) => {
      const cedula = await this.api.leerCedula(lectura);
      if (!vigente()) {
        return;
      }
      this.olvidarPaciente();
      this.escaneado.set(true);
      this.tipo.set(
        this.tiposDocumento().find((t) => t.idTipoDocumento === cedula.idTipoDocumento) ?? null,
      );
      this.numero.set(cedula.nroDocumento);
      this.datos.set(cedula);
      this.ir(this.tipo() ? this.siguienteDato() : 'documento');
    });
  }

  completarDatos(cambios: Partial<Editables>): void {
    this.datos.update((d) => ({ ...d, ...cambios }));
    this.ir(this.siguienteDato());
  }

  async confirmarDatos(): Promise<void> {
    await this.ejecutar(async (vigente) => {
      const d = this.datos() as Editables;
      const guardado = await this.api.guardarPaciente({
        idTipoDocumento: this.tipo()!.idTipoDocumento,
        nroDocumento: this.numero(),
        primerNombre: d.primerNombre,
        segundoNombre: d.segundoNombre || null,
        primerApellido: d.primerApellido,
        segundoApellido: d.segundoApellido || null,
        idGenero: d.idGenero,
        fechaNacimiento: d.fechaNacimiento,
      });
      if (!vigente()) {
        return;
      }
      this.datos.set(guardado.paciente);
      this.guardado.set(guardado);
      if (!guardado.preguntarMaternidad) {
        this.respuestas.update(({ mental, oncologica }) => ({ mental, oncologica }));
      }
      this.ir(guardado.atencionPendiente ? 'ya-registrado' : this.preguntas()[0]);
    });
  }

  responder(pregunta: Pregunta, respuesta: boolean): void {
    this.respuestas.update((r) => ({ ...r, [pregunta]: respuesta }));
    this.ir(this.preguntas().find((p) => this.respuestas()[p] === undefined) ?? 'confirmar');
  }

  async registrarLlegada(): Promise<void> {
    await this.ejecutar(async (vigente) => {
      const r = this.respuestas();
      await this.api.registrarLlegada({
        idPaciente: this.guardado()!.paciente.idPaciente,
        condicionMaternidad: r.maternidad ?? false,
        condicionMental: r.mental!,
        condicionOncologica: r.oncologica!,
      });
      if (vigente()) {
        this.ir('registrado');
      }
    });
  }

  volver(): void {
    const paso = this.paso();
    const posicion = this.preguntas().indexOf(paso as Pregunta);

    if (posicion >= 0) {
      this.ir(posicion === 0 ? 'datos' : this.preguntas()[posicion - 1]);
      return;
    }

    const alDocumento = this.escaneado() ? 'documento' : 'numero';
    switch (paso) {
      case 'documento':
        this.reiniciar();
        break;
      case 'numero':
        this.ir('documento');
        break;
      case 'nombres':
        this.ir(this.datosCompletos() ? 'datos' : alDocumento);
        break;
      case 'nacimiento':
        this.ir(this.datosCompletos() ? 'datos' : 'nombres');
        break;
      case 'genero':
        this.ir(this.datosCompletos() ? 'datos' : 'nacimiento');
        break;
      case 'datos':
        this.ir(alDocumento);
        break;
      case 'confirmar':
        this.ir('oncologica');
        break;
    }
  }

  ir(paso: Paso): void {
    this.error.set('');
    this.paso.set(paso);
  }

  private siguienteDato(): Paso {
    const d = this.datos();
    if (!d.primerNombre || !d.primerApellido) {
      return 'nombres';
    }
    if (!d.fechaNacimiento) {
      return 'nacimiento';
    }
    return d.idGenero ? 'datos' : 'genero';
  }

  private olvidarPaciente(): void {
    this.datos.set(SIN_DATOS);
    this.respuestas.set({});
    this.guardado.set(null);
    this.escaneado.set(false);
  }

  /** Evita el doble toque y muestra los errores. */
  private async ejecutar(accion: (vigente: () => boolean) => Promise<void>): Promise<void> {
    if (this.ocupado()) {
      return;
    }

    const turno = this.turno;
    const vigente = () => turno === this.turno;
    this.ocupado.set(true);
    this.error.set('');
    try {
      await accion(vigente);
    } catch (error) {
      if (vigente()) {
        this.error.set(mensajeDeError(error));
      }
    } finally {
      if (vigente()) {
        this.ocupado.set(false);
      }
    }
  }
}
