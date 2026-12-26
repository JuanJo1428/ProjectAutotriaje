import { Routes } from '@angular/router';
import { conRol, irASuInicio } from './nucleo/permisos';

export const rutas: Routes = [
  { path: '', pathMatch: 'full', canActivate: [irASuInicio], children: [] },
  {
    path: 'ingresar',
    title: 'Ingresar - GHIPS',
    loadComponent: () => import('./acceso/ingresar').then((m) => m.Ingresar),
  },
  {
    path: 'quiosco',
    title: 'Registro de llegada - GHIPS',
    canActivate: [conRol('Quiosco', 'Personal', 'Administrador')],
    loadComponent: () => import('./quiosco/quiosco').then((m) => m.Quiosco),
  },
  {
    path: '',
    canActivate: [conRol('Personal', 'Administrador')],
    loadComponent: () => import('./personal/marco').then((m) => m.Marco),
    children: [
      {
        path: 'sala-espera',
        title: 'Sala de espera - GHIPS',
        loadComponent: () => import('./personal/sala-espera').then((m) => m.SalaEspera),
      },
      {
        path: 'usuarios',
        title: 'Usuarios - GHIPS',
        canActivate: [conRol('Administrador')],
        loadComponent: () => import('./personal/usuarios').then((m) => m.Usuarios),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
