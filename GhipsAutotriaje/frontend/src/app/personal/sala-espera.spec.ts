import { TestBed } from '@angular/core/testing';
import { Api } from '../nucleo/api';
import { PacienteEnEspera } from '../nucleo/modelos';
import { SalaEspera } from './sala-espera';

function paciente(
  idAtencion: number,
  nombreCompleto: string,
  cambios: Partial<PacienteEnEspera> = {},
): PacienteEnEspera {
  return {
    idAtencion,
    nombreCompleto,
    tipoDocumento: 'CC',
    nroDocumento: `100${idAtencion}`,
    edad: 40,
    fechaRegistro: '2026-01-05T08:00:00-05:00',
    minutosEspera: 10,
    autotriajeTerminado: true,
    nivelPrioridad: 3,
    motivosPriorizacion: [],
    ...cambios,
  };
}

describe('SalaEspera', () => {
  // jsdom no implementa las ventanas modales.
  beforeAll(() => (HTMLDialogElement.prototype.showModal ??= vi.fn()));

  const api = {
    listarSalaEspera: vi.fn(),
    consultarAtencion: vi.fn(),
  };

  async function mostrar(): Promise<HTMLElement> {
    vi.clearAllMocks();
    api.listarSalaEspera.mockResolvedValue([
      paciente(1, 'MARIA MUÑOZ', { nivelPrioridad: 4, motivosPriorizacion: ['Maternidad'] }),
      paciente(2, 'JOSE PÉREZ', { nivelPrioridad: 1 }),
      paciente(3, 'LUIS GIL', { nivelPrioridad: null, autotriajeTerminado: false }),
    ]);
    api.consultarAtencion.mockResolvedValue({
      motivoConsulta: 'Dolor de cabeza',
      sintomaPredominante: 'Cefalea',
      respuestas: [],
    });
    TestBed.configureTestingModule({ providers: [{ provide: Api, useValue: api }] });
    const sala = TestBed.createComponent(SalaEspera);
    await sala.whenStable();
    return sala.nativeElement as HTMLElement;
  }

  const nombres = (pagina: HTMLElement) =>
    [...pagina.querySelectorAll('li .nombre')].map((n) => n.textContent.trim());

  it('respeta el orden de la API, aunque haya alguien de nivel I más abajo', async () => {
    expect(nombres(await mostrar())).toEqual(['MARIA MUÑOZ', 'JOSE PÉREZ', 'LUIS GIL']);
  });

  it('busca sin importar las tildes y conserva el puesto en la lista', async () => {
    const pagina = await mostrar();
    const buscar = pagina.querySelector<HTMLInputElement>('input[type=search]')!;
    buscar.value = 'perez';
    buscar.dispatchEvent(new Event('input'));

    await vi.waitFor(() => expect(nombres(pagina)).toEqual(['JOSE PÉREZ']));
    expect(pagina.querySelector('.puesto')?.textContent).toContain('2');
  });

  it('solo abre el detalle de quien terminó el autotriaje', async () => {
    const pagina = await mostrar();
    const filas = pagina.querySelectorAll<HTMLElement>('li');

    filas[2].click();
    expect(api.consultarAtencion).not.toHaveBeenCalled();

    filas[1].click();
    await vi.waitFor(() =>
      expect(pagina.querySelector('dialog')?.textContent).toContain('Dolor de cabeza'),
    );
  });
});
