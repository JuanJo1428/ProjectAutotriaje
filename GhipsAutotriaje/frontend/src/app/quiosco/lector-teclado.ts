/** El lector de cédulas se comporta como un teclado: escribe los campos separados por Tab y termina con Enter. */
export interface EventosLector {
  /** Lectura completa del escáner. */
  lectura: (texto: string) => void;
  /** Una persona escribió con un teclado físico. */
  tecleo: (texto: string) => void;
}

/** Entre tecla y tecla el lector tarda mucho menos que esto. Al pasar el tiempo, lo acumulado lo escribió alguien. */
const PAUSA_MS = 300;

/** Distingue lo que escribe el lector de lo que escribe una persona, sin tener que avisar que se va a escanear. */
export class LectorTeclado {
  private acumulado = '';
  private pausa?: ReturnType<typeof setTimeout>;

  constructor(private readonly eventos: EventosLector) {}

  alPresionar(evento: KeyboardEvent): void {
    if (evento.ctrlKey || evento.altKey || evento.metaKey) {
      return;
    }

    // Sin nada acumulado, Tab, Enter y espacio son de quien navega con el teclado.
    const empieza = this.acumulado === '';
    if (empieza && !/^[0-9A-Za-z]$/.test(evento.key)) {
      return;
    }

    if (evento.key === 'Enter') {
      evento.preventDefault();
      this.terminar();
    } else if (evento.key === 'Tab' || evento.key.length === 1) {
      evento.preventDefault();
      this.acumulado += evento.key === 'Tab' ? '\t' : evento.key;
      clearTimeout(this.pausa);
      this.pausa = setTimeout(() => this.terminar(), PAUSA_MS);
    }
  }

  detener(): void {
    clearTimeout(this.pausa);
    this.acumulado = '';
  }

  private terminar(): void {
    const texto = this.acumulado;
    this.detener();
    if (texto.includes('\t')) {
      this.eventos.lectura(texto);
    } else {
      this.eventos.tecleo(texto);
    }
  }
}
