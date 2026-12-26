import { crearFecha, duracion, edad, fechaEnPalabras, hoy } from './fechas';

describe('fechas', () => {
  it('escribe la fecha en palabras sin correr el día por la zona horaria', () => {
    expect(fechaEnPalabras('1990-01-01')).toBe('1 de enero de 1990');
  });

  it('no acepta fechas que no existen', () => {
    expect(crearFecha(31, 2, 1990)).toBeNull();
    expect(crearFecha(29, 2, 2023)).toBeNull();
    expect(crearFecha(29, 2, 2024)).toBe('2024-02-29');
  });

  it('calcula los años cumplidos', () => {
    expect(edad('2000-06-15', '2026-06-14')).toBe(25);
    expect(edad('2000-06-15', '2026-06-15')).toBe(26);
  });

  it('usa el día de este equipo y no el de Londres', () => {
    expect(hoy(new Date(2026, 0, 5, 23, 59))).toBe('2026-01-05');
  });

  it('muestra el tiempo de espera', () => {
    expect([0, 1, 59, 60, 135].map(duracion)).toEqual([
      'Menos de 1 min',
      '1 min',
      '59 min',
      '1 h 0 min',
      '2 h 15 min',
    ]);
  });
});
