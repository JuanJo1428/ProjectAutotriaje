import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs';
import { Sesion } from './sesion';

/** Si la sesión venció o el administrador la cerró, vuelve a la pantalla de ingreso. */
export const sesionVencida: HttpInterceptorFn = (solicitud, siguiente) => {
  const router = inject(Router);
  const sesion = inject(Sesion);
  // Al consultar o iniciar la sesión, un 401 es una respuesta normal.
  const esDeSesion = solicitud.url.endsWith('/sesion');

  return siguiente(solicitud).pipe(
    tap({
      error: (error: unknown) => {
        if (!esDeSesion && error instanceof HttpErrorResponse && error.status === 401) {
          sesion.olvidar();
          void router.navigateByUrl('/ingresar');
        }
      },
    }),
  );
};
