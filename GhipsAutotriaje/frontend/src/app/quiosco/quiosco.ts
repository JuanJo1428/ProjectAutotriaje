import { NgTemplateOutlet } from '@angular/common';
import {
  Component,
  DestroyRef,
  ElementRef,
  computed,
  effect,
  inject,
  signal,
  untracked,
  viewChild,
} from '@angular/core';
import { Router } from '@angular/router';
import { fechaEnPalabras } from '../compartido/fechas';
import { Dialogo } from '../compartido/dialogo';
import { Hora } from '../compartido/hora';
import { Icono } from '../compartido/icono';
import { Pie } from '../compartido/pie';
import { Sesion } from '../nucleo/sesion';
import { Inactividad } from './inactividad';
import { LectorTeclado } from './lector-teclado';
import { PasoNacimiento } from './paso-nacimiento';
import { PasoNombres } from './paso-nombres';
import { Paso, Pregunta, Registro } from './registro';
import { TecladoNumerico } from './teclado-numerico';
import { Voz } from './voz';

/** Documento, datos, preguntas y final. */
const ETAPAS = 4;

const ETAPA_DE: Record<Paso, number> = {
  inicio: -1,
  documento: 0,
  numero: 0,
  nombres: 1,
  nacimiento: 1,
  genero: 1,
  datos: 1,
  maternidad: 2,
  mental: 2,
  oncologica: 2,
  confirmar: 2,
  registrado: 3,
  'ya-registrado': 3,
};

// El texto de las preguntas es el de la aplicación anterior: no cambiarlo sin validarlo con los médicos.
const PREGUNTAS: Record<Pregunta, { titulo: string; texto: string; resumen: string }> = {
  maternidad: {
    titulo: 'Evaluación de Maternidad',
    texto: '¿Se encuentra usted actualmente embarazada o ha tenido un parto reciente?',
    resumen: 'Embarazo o parto reciente',
  },
  mental: {
    titulo: 'Evaluación de Salud Mental',
    texto:
      '¿Actualmente presenta o ha presentado recientemente una condición de salud mental que requiera atención médica?',
    resumen: 'Condición de salud mental',
  },
  oncologica: {
    titulo: 'Evaluación de Condición Oncológica',
    texto: '¿Actualmente se encuentra en tratamiento o seguimiento por una enfermedad oncológica?',
    resumen: 'Enfermedad oncológica',
  },
};

/** La API acepta hasta 20 caracteres si el tipo de documento no define un máximo. */
const LONGITUD_MAXIMA = 20;
const SEGUNDOS_FINAL = 15;
const PULSACION_LARGA_MS = 2000;

@Component({
  selector: 'ghips-quiosco',
  imports: [
    Dialogo,
    Hora,
    Icono,
    NgTemplateOutlet,
    PasoNacimiento,
    PasoNombres,
    Pie,
    TecladoNumerico,
  ],
  providers: [Registro, Inactividad, Voz],
  templateUrl: './quiosco.html',
  styleUrl: './quiosco.css',
  host: {
    '(document:keydown)': 'alPresionarTecla($event)',
    '(document:pointerdown)': 'inactividad.seguir()',
    '(contextmenu)': '$event.preventDefault()',
  },
})
export class Quiosco {
  protected readonly registro = inject(Registro);
  protected readonly inactividad = inject(Inactividad);
  protected readonly voz = inject(Voz);
  private readonly sesion = inject(Sesion);
  private readonly router = inject(Router);

  private readonly contenido = viewChild.required<ElementRef<HTMLElement>>('contenido');
  private readonly nombres = viewChild(PasoNombres);
  private readonly nacimiento = viewChild(PasoNacimiento);

  protected readonly etapas = ETAPAS;
  protected readonly etapa = computed(() => ETAPA_DE[this.registro.paso()]);
  protected readonly terminado = computed(() => this.etapa() === 3);
  protected readonly pregunta = computed(() => {
    const id = this.registro.paso() as Pregunta;
    return { id, ...PREGUNTAS[id] };
  });
  protected readonly principal = computed(() => {
    switch (this.registro.paso()) {
      case 'numero':
      case 'nombres':
      case 'nacimiento':
      case 'datos':
        return 'Continuar';
      case 'confirmar':
        return 'Registrar llegada';
      default:
        return '';
    }
  });

  protected readonly longitudMaxima = computed(
    () => this.registro.tipo()?.longitudMaxima ?? LONGITUD_MAXIMA,
  );
  /** Con separación de miles, como en la cédula, es más fácil de revisar. */
  protected readonly numeroLegible = computed(() =>
    this.registro.numero().replace(/\B(?=(\d{3})+(?!\d))/g, '.'),
  );

  protected readonly fichaDatos = computed<{ titulo: string; valor: string; paso?: Paso }[]>(() => {
    const d = this.registro.datos();
    if (!this.registro.datosCompletos()) {
      return [];
    }
    const genero = this.registro.generos().find((g) => g.idGenero === d.idGenero);
    return [
      { titulo: 'Tipo de Documento', valor: this.registro.tipo()?.descripcion ?? '' },
      { titulo: 'Número de Documento', valor: this.numeroLegible() },
      { titulo: 'Primer Nombre', valor: d.primerNombre!, paso: 'nombres' },
      { titulo: 'Segundo Nombre', valor: d.segundoNombre ?? '', paso: 'nombres' },
      { titulo: 'Primer Apellido', valor: d.primerApellido!, paso: 'nombres' },
      { titulo: 'Segundo Apellido', valor: d.segundoApellido ?? '', paso: 'nombres' },
      {
        titulo: 'Fecha de Nacimiento',
        valor: fechaEnPalabras(d.fechaNacimiento!),
        paso: 'nacimiento',
      },
      { titulo: 'Sexo Biológico', valor: genero?.descripcion ?? 'Sin definir', paso: 'genero' },
    ];
  });
  protected readonly fichaRespuestas = computed(() =>
    this.registro.preguntas().map((id) => ({
      titulo: PREGUNTAS[id].resumen,
      valor: this.registro.respuestas()[id] ? 'Sí' : 'No',
      paso: id as Paso,
    })),
  );

  protected readonly letraGrande = signal(false);
  protected readonly confirmandoSalida = signal(false);
  protected readonly opcionesEquipo = signal(false);
  protected readonly esPersonal = computed(() => this.sesion.usuario()?.rol !== 'Quiosco');
  protected readonly segundosFinal = signal(SEGUNDOS_FINAL);

  private readonly lector = new LectorTeclado({
    lectura: (texto) => void this.alEscanear(texto),
    tecleo: (texto) => this.escribirNumero(texto),
  });
  private pulsacion?: ReturnType<typeof setTimeout>;
  private relojFinal?: ReturnType<typeof setInterval>;

  constructor() {
    const pagina = document.documentElement;
    pagina.classList.add('modo-quiosco');
    effect(() => pagina.classList.toggle('letra-grande', this.letraGrande()));

    effect(() => {
      const paso = this.registro.paso();
      untracked(() => this.alCambiarPaso(paso));
    });

    inject(DestroyRef).onDestroy(() => {
      pagina.classList.remove('modo-quiosco', 'letra-grande');
      this.lector.detener();
      clearInterval(this.relojFinal);
      clearTimeout(this.pulsacion);
    });
  }

  protected continuar(): void {
    switch (this.registro.paso()) {
      case 'numero':
        void this.registro.buscar();
        break;
      case 'nombres':
        this.nombres()?.continuar();
        break;
      case 'nacimiento':
        this.nacimiento()?.continuar();
        break;
      case 'datos':
        void this.registro.confirmarDatos();
        break;
      case 'confirmar':
        void this.registro.registrarLlegada();
        break;
    }
  }

  protected terminar(): void {
    this.confirmandoSalida.set(false);
    this.letraGrande.set(false);
    this.registro.reiniciar();
  }

  protected leerPantalla(): void {
    if (this.voz.hablando()) {
      this.voz.callar();
      return;
    }
    // Solo se leen los textos marcados: nunca los datos del paciente, que oiría toda la sala.
    const partes = this.contenido().nativeElement.querySelectorAll('[data-voz]');
    this.voz.leer([...partes].map((p) => p.textContent.trim()).join('. '));
  }

  /** Las opciones del equipo están ocultas para los pacientes: hay que sostener el logo dos segundos. */
  protected empezarPulsacion(): void {
    this.pulsacion = setTimeout(() => this.opcionesEquipo.set(true), PULSACION_LARGA_MS);
  }

  protected soltarPulsacion(): void {
    clearTimeout(this.pulsacion);
  }

  protected async cerrarSesion(): Promise<void> {
    await this.sesion.cerrar().catch(() => undefined);
    await this.router.navigateByUrl('/ingresar');
  }

  protected irASala(): void {
    void this.router.navigateByUrl('/sala-espera');
  }

  protected alPresionarTecla(evento: KeyboardEvent): void {
    this.inactividad.seguir();

    const paso = this.registro.paso();
    const esperaDocumento = paso === 'inicio' || paso === 'documento' || paso === 'numero';
    const hayDialogo = this.confirmandoSalida() || this.opcionesEquipo();
    if (!esperaDocumento || hayDialogo || this.registro.ocupado()) {
      return;
    }

    if (paso === 'numero' && evento.key === 'Backspace') {
      this.registro.escribirNumero(this.registro.numero().slice(0, -1));
    } else {
      this.lector.alPresionar(evento);
      // En un computador, Enter busca el número escrito. Sobre un botón, Enter ya hace lo del botón.
      const enBoton = evento.target instanceof HTMLButtonElement;
      if (paso === 'numero' && evento.key === 'Enter' && !enBoton && !this.registro.ocupado()) {
        void this.registro.buscar();
      }
    }
  }

  private async alEscanear(texto: string): Promise<void> {
    if (this.registro.paso() === 'inicio') {
      await this.registro.empezar();
    }
    if (this.registro.tiposDocumento().length > 0) {
      await this.registro.leerCedula(texto);
    }
  }

  private escribirNumero(texto: string): void {
    if (this.registro.paso() === 'numero') {
      const numero = this.registro.numero() + texto.replace(/\D/g, '');
      this.registro.escribirNumero(numero.slice(0, this.longitudMaxima()));
    }
  }

  private alCambiarPaso(paso: Paso): void {
    this.voz.callar();
    this.lector.detener();
    clearInterval(this.relojFinal);

    if (paso === 'inicio') {
      this.inactividad.detener();
    } else if (paso === 'registrado' || paso === 'ya-registrado') {
      this.inactividad.detener();
      this.segundosFinal.set(SEGUNDOS_FINAL);
      this.relojFinal = setInterval(() => {
        this.segundosFinal.update((s) => s - 1);
        if (this.segundosFinal() <= 0) {
          this.terminar();
        }
      }, 1000);
    } else {
      this.inactividad.vigilar(() => this.terminar());
    }

    // El lector de pantalla anuncia el título de cada paso.
    setTimeout(() => {
      const zona = this.contenido().nativeElement;
      zona.scrollTop = 0;
      zona.querySelector<HTMLElement>('h1')?.focus();
    });
  }
}
