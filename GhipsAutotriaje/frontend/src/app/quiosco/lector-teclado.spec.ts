import { LectorTeclado } from './lector-teclado';

describe('LectorTeclado', () => {
  let lecturas: string[];
  let tecleos: string[];
  let lector: LectorTeclado;

  beforeEach(() => {
    vi.useFakeTimers();
    lecturas = [];
    tecleos = [];
    lector = new LectorTeclado({
      lectura: (t) => lecturas.push(t),
      tecleo: (t) => tecleos.push(t),
    });
  });

  afterEach(() => vi.useRealTimers());

  function presionar(...teclas: string[]): KeyboardEvent[] {
    return teclas.map((key) => {
      const evento = new KeyboardEvent('keydown', { key, cancelable: true });
      lector.alPresionar(evento);
      return evento;
    });
  }

  it('reconoce la lectura de una cédula', () => {
    presionar(...'0123', 'Tab', 'Shift', ...'PÉREZ', 'Tab', ...'O+', 'Enter');

    expect(lecturas).toEqual(['0123\tPÉREZ\tO+']);
    expect(tecleos).toEqual([]);
  });

  it('entrega la lectura aunque el lector no termine con Enter', () => {
    presionar(...'0123', 'Tab', ...'PEREZ');
    vi.advanceTimersByTime(300);

    expect(lecturas).toEqual(['0123\tPEREZ']);
  });

  it('reconoce los números escritos con un teclado', () => {
    presionar('7');
    vi.advanceTimersByTime(300);
    presionar('1');
    vi.advanceTimersByTime(300);

    expect(tecleos).toEqual(['7', '1']);
    expect(lecturas).toEqual([]);
  });

  it('no interfiere con quien navega usando el teclado', () => {
    const eventos = presionar('Tab', 'Enter', ' ', 'ArrowDown');

    expect(eventos.some((e) => e.defaultPrevented)).toBe(false);
  });
});
