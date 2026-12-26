import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { Api } from '../nucleo/api';
import { DatosPaciente, Paciente, TipoDocumento } from '../nucleo/modelos';
import { Registro } from './registro';

const CC: TipoDocumento = {
  idTipoDocumento: 2,
  nombre: 'CC',
  descripcion: 'Cédula de Ciudadanía',
  longitudMinima: 6,
  longitudMaxima: 10,
};

const ANA: Paciente = {
  idPaciente: 7,
  idTipoDocumento: 2,
  nroDocumento: '1020304',
  primerNombre: 'ANA',
  segundoNombre: null,
  primerApellido: 'PEREZ',
  segundoApellido: null,
  idGenero: 1,
  fechaNacimiento: '1980-03-11',
};

describe('Registro', () => {
  const api = {
    listarTiposDocumento: vi.fn(),
    listarGeneros: vi.fn(),
    consultarPaciente: vi.fn(),
    leerCedula: vi.fn(),
    guardarPaciente: vi.fn(),
    registrarLlegada: vi.fn(),
  };
  let registro: Registro;

  beforeEach(async () => {
    vi.resetAllMocks();
    api.listarTiposDocumento.mockResolvedValue([CC]);
    api.listarGeneros.mockResolvedValue([{ idGenero: 1, descripcion: 'Femenino' }]);
    api.consultarPaciente.mockResolvedValue({ paciente: ANA });
    api.guardarPaciente.mockImplementation((datos: DatosPaciente) =>
      Promise.resolve({
        paciente: { ...datos, idPaciente: 7 },
        preguntarMaternidad: true,
        atencionPendiente: null,
      }),
    );

    TestBed.configureTestingModule({ providers: [Registro, { provide: Api, useValue: api }] });
    registro = TestBed.inject(Registro);
    await registro.empezar();
  });

  async function identificar(): Promise<void> {
    registro.elegirTipo(CC);
    registro.escribirNumero('1020304');
    await registro.buscar();
  }

  it('lleva a un paciente conocido hasta registrar su llegada', async () => {
    await identificar();
    expect(registro.paso()).toBe('datos');

    await registro.confirmarDatos();
    registro.responder('maternidad', false);
    registro.responder('mental', true);
    registro.responder('oncologica', false);
    expect(registro.paso()).toBe('confirmar');

    await registro.registrarLlegada();
    expect(registro.paso()).toBe('registrado');
    expect(api.registrarLlegada).toHaveBeenCalledWith({
      idPaciente: 7,
      condicionMaternidad: false,
      condicionMental: true,
      condicionOncologica: false,
    });
  });

  it('pide solo los datos que faltan', async () => {
    api.consultarPaciente.mockResolvedValue({ paciente: null });
    await identificar();
    expect(registro.paso()).toBe('nombres');

    registro.completarDatos({ primerNombre: 'ANA', primerApellido: 'PEREZ' });
    expect(registro.paso()).toBe('nacimiento');
    registro.completarDatos({ fechaNacimiento: '1980-03-11' });
    expect(registro.paso()).toBe('genero');
    registro.completarDatos({ idGenero: 1 });
    expect(registro.paso()).toBe('datos');
  });

  it('no busca un documento con menos números de los permitidos', async () => {
    registro.elegirTipo(CC);
    registro.escribirNumero('12345');
    await registro.buscar();

    expect(api.consultarPaciente).not.toHaveBeenCalled();
    expect(registro.error()).toContain('al menos 6');
  });

  it('al escanear la cédula pasa directo a confirmar los datos', async () => {
    api.leerCedula.mockResolvedValue(ANA);
    await registro.leerCedula('lectura');

    expect(registro.paso()).toBe('datos');
    expect(registro.numero()).toBe('1020304');

    registro.volver();
    expect(registro.paso()).toBe('documento');
  });

  it('omite la pregunta de maternidad cuando la API dice que no aplica', async () => {
    api.guardarPaciente.mockResolvedValue({
      paciente: ANA,
      preguntarMaternidad: false,
      atencionPendiente: null,
    });
    await identificar();
    await registro.confirmarDatos();

    expect(registro.paso()).toBe('mental');
  });

  it('avisa si el paciente ya estaba registrado', async () => {
    api.guardarPaciente.mockResolvedValue({
      paciente: ANA,
      preguntarMaternidad: true,
      atencionPendiente: { idAtencion: 1, autotriajeTerminado: false },
    });
    await identificar();
    await registro.confirmarDatos();

    expect(registro.paso()).toBe('ya-registrado');
  });

  it('después de corregir una respuesta vuelve al resumen', async () => {
    await identificar();
    await registro.confirmarDatos();
    registro.responder('maternidad', false);
    registro.responder('mental', false);
    registro.responder('oncologica', false);

    registro.ir('mental');
    registro.responder('mental', true);

    expect(registro.paso()).toBe('confirmar');
    expect(registro.respuestas()).toEqual({ maternidad: false, mental: true, oncologica: false });
  });

  it('no muestra a la persona siguiente una respuesta que llegó tarde', async () => {
    let responder!: (valor: { paciente: Paciente }) => void;
    api.consultarPaciente.mockReturnValue(new Promise((resolve) => (responder = resolve)));
    registro.elegirTipo(CC);
    registro.escribirNumero('1020304');
    const busqueda = registro.buscar();

    registro.reiniciar();
    responder({ paciente: ANA });
    await busqueda;

    expect(registro.paso()).toBe('inicio');
    expect(registro.datos()).toEqual({});
    expect(registro.numero()).toBe('');
  });

  it('un doble toque registra la llegada una sola vez', async () => {
    await identificar();
    await registro.confirmarDatos();
    registro.responder('maternidad', false);
    registro.responder('mental', false);
    registro.responder('oncologica', false);

    await Promise.all([registro.registrarLlegada(), registro.registrarLlegada()]);

    expect(api.registrarLlegada).toHaveBeenCalledTimes(1);
  });

  it('si falla la conexión se queda en la pantalla y deja intentar de nuevo', async () => {
    api.consultarPaciente.mockRejectedValueOnce(new HttpErrorResponse({ status: 0 }));
    await identificar();
    expect(registro.paso()).toBe('numero');
    expect(registro.error()).toContain('No hay conexión');

    await registro.buscar();
    expect(registro.paso()).toBe('datos');
    expect(registro.error()).toBe('');
  });
});
