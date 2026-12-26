export const MESES = [
  'enero',
  'febrero',
  'marzo',
  'abril',
  'mayo',
  'junio',
  'julio',
  'agosto',
  'septiembre',
  'octubre',
  'noviembre',
  'diciembre',
] as const;

/** "1990-05-20" -> "20 de mayo de 1990". No usa Date para que la zona horaria no cambie el día. */
export function fechaEnPalabras(iso: string): string {
  const [anio, mes, dia] = iso.split('-').map(Number);
  return `${dia} de ${MESES[mes - 1]} de ${anio}`;
}

/** Devuelve AAAA-MM-DD, o null si esa fecha no existe (por ejemplo, 31 de febrero). */
export function crearFecha(dia: number, mes: number, anio: number): string | null {
  const fecha = new Date(Date.UTC(anio, mes - 1, dia));
  const existe =
    fecha.getUTCFullYear() === anio &&
    fecha.getUTCMonth() === mes - 1 &&
    fecha.getUTCDate() === dia;
  return existe ? fecha.toISOString().slice(0, 10) : null;
}

/** Hoy en este equipo, como AAAA-MM-DD. */
export function hoy(ahora = new Date()): string {
  const dos = (n: number) => String(n).padStart(2, '0');
  return `${ahora.getFullYear()}-${dos(ahora.getMonth() + 1)}-${dos(ahora.getDate())}`;
}

export function duracion(minutos: number): string {
  if (minutos < 1) {
    return 'Menos de 1 min';
  }
  return minutos < 60 ? `${minutos} min` : `${Math.floor(minutos / 60)} h ${minutos % 60} min`;
}

/** Años cumplidos entre dos fechas AAAA-MM-DD. */
export function edad(nacimiento: string, fecha: string): number {
  const [a1, m1, d1] = nacimiento.split('-').map(Number);
  const [a2, m2, d2] = fecha.split('-').map(Number);
  return a2 - a1 - (m2 < m1 || (m2 === m1 && d2 < d1) ? 1 : 0);
}
