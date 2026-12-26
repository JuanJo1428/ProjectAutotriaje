import { TestBed } from '@angular/core/testing';
import { Inactividad, SEGUNDOS_AVISO, SEGUNDOS_SIN_USO } from './inactividad';

describe('Inactividad', () => {
  let inactividad: Inactividad;
  let vencida: ReturnType<typeof vi.fn<() => void>>;

  beforeEach(() => {
    vi.useFakeTimers();
    TestBed.configureTestingModule({ providers: [Inactividad] });
    inactividad = TestBed.inject(Inactividad);
    vencida = vi.fn<() => void>();
    inactividad.vigilar(vencida);
  });

  afterEach(() => vi.useRealTimers());

  it('primero avisa y después borra', () => {
    vi.advanceTimersByTime((SEGUNDOS_SIN_USO - 1) * 1000);
    expect(inactividad.aviso()).toBe(0);

    vi.advanceTimersByTime(1000);
    expect(inactividad.aviso()).toBe(SEGUNDOS_AVISO);
    expect(vencida).not.toHaveBeenCalled();

    vi.advanceTimersByTime(SEGUNDOS_AVISO * 1000);
    expect(vencida).toHaveBeenCalledTimes(1);
  });

  it('empieza de cero cuando la persona toca la pantalla', () => {
    vi.advanceTimersByTime((SEGUNDOS_SIN_USO + 5) * 1000);
    inactividad.seguir();
    expect(inactividad.aviso()).toBe(0);

    vi.advanceTimersByTime((SEGUNDOS_SIN_USO - 1) * 1000);
    expect(vencida).not.toHaveBeenCalled();
  });
});
