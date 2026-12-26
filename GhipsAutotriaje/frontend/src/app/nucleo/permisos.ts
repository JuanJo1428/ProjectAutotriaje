import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Rol } from './modelos';
import { Sesion } from './sesion';

export function inicioDe(rol: Rol): string {
  return rol === 'Quiosco' ? '/quiosco' : '/sala-espera';
}

/**
 * Deja entrar solo a esos roles. Es una comodidad para no mostrar pantallas que no sirven:
 * quien protege la información es la API.
 */
export function conRol(...roles: Rol[]): CanActivateFn {
  return async () => {
    const router = inject(Router);
    const usuario = await inject(Sesion)
      .recuperar()
      .catch(() => null);

    if (!usuario) {
      return router.parseUrl('/ingresar');
    }
    return roles.includes(usuario.rol) || router.parseUrl(inicioDe(usuario.rol));
  };
}

export const irASuInicio: CanActivateFn = async () => {
  const router = inject(Router);
  const usuario = await inject(Sesion)
    .recuperar()
    .catch(() => null);

  return router.parseUrl(usuario ? inicioDe(usuario.rol) : '/ingresar');
};
