import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withNavigationErrorHandler } from '@angular/router';
import { sesionVencida } from './nucleo/sesion-vencida';
import { rutas } from './rutas';

export const configuracion: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(
      rutas,
      // Tras instalar una versión nueva, una pestaña abierta pide archivos que ya no existen: se recarga.
      withNavigationErrorHandler((falla) => location.assign(falla.url)),
    ),
    provideHttpClient(withInterceptors([sesionVencida])),
  ],
};
