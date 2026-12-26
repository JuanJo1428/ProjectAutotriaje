import { HttpErrorResponse } from '@angular/common/http';

/** Verdadero si no se pudo hablar con el sistema: no hay red o el servidor está caído. */
export function esFallaDelSistema(error: unknown): boolean {
  return !(error instanceof HttpErrorResponse) || error.status === 0 || error.status >= 500;
}

/** Texto para mostrar a la persona. La API ya envía sus mensajes en español. */
export function mensajeDeError(error: unknown): string {
  if (esFallaDelSistema(error)) {
    return 'No hay conexión con el sistema. Espere un momento e intente de nuevo.';
  }

  const cuerpo = (error as HttpErrorResponse).error as {
    detail?: string;
    errors?: Record<string, string[]>;
  } | null;
  const primerError = Object.values(cuerpo?.errors ?? {})[0]?.[0];

  return primerError ?? cuerpo?.detail ?? 'No fue posible completar la acción. Intente de nuevo.';
}
