import { HttpErrorResponse, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { Api } from './api';
import { Rol } from './modelos';
import { conRol, irASuInicio } from './permisos';
import { sesionVencida } from './sesion-vencida';

@Component({ template: '' })
class Pantalla {}

describe('acceso a las pantallas', () => {
  let router: Router;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([sesionVencida])),
        provideHttpClientTesting(),
        provideRouter([
          { path: '', pathMatch: 'full', canActivate: [irASuInicio], children: [] },
          { path: 'ingresar', component: Pantalla },
          { path: 'quiosco', component: Pantalla, canActivate: [conRol('Quiosco', 'Personal')] },
          { path: 'sala-espera', component: Pantalla, canActivate: [conRol('Personal')] },
        ]),
      ],
    });
    router = TestBed.inject(Router);
    http = TestBed.inject(HttpTestingController);
  });

  async function abrir(ruta: string, rol: Rol | null): Promise<string> {
    const navegacion = router.navigateByUrl(ruta);
    await vi.waitFor(() => {
      const consulta = http.expectOne('/api/v1/sesion');
      if (rol) {
        consulta.flush({ nombreUsuario: 'x', nombreCompleto: 'X', rol });
      } else {
        consulta.flush(null, { status: 401, statusText: 'Unauthorized' });
      }
    });
    await navegacion;
    return router.url;
  }

  it('sin sesión lleva a ingresar', async () => {
    expect(await abrir('/sala-espera', null)).toBe('/ingresar');
  });

  it('la tablet no entra a la sala de espera', async () => {
    expect(await abrir('/sala-espera', 'Quiosco')).toBe('/quiosco');
  });

  it('cada quien empieza en su pantalla', async () => {
    expect(await abrir('/', 'Personal')).toBe('/sala-espera');
  });

  it('si la sesión vence, vuelve a ingresar', async () => {
    await abrir('/sala-espera', 'Personal');

    const lista = TestBed.inject(Api).listarSalaEspera();
    http.expectOne('/api/v1/sala-espera').flush(null, { status: 401, statusText: 'Unauthorized' });

    await expect(lista).rejects.toBeInstanceOf(HttpErrorResponse);
    await vi.waitFor(() => expect(router.url).toBe('/ingresar'));
  });
});
