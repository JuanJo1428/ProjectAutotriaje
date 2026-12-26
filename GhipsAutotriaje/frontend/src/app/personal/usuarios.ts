import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Dialogo } from '../compartido/dialogo';
import { Icono } from '../compartido/icono';
import { Api } from '../nucleo/api';
import { mensajeDeError } from '../nucleo/errores';
import { Rol, Usuario } from '../nucleo/modelos';

type Ventana = { tipo: 'crear' } | { tipo: 'editar' | 'clave'; usuario: Usuario };

@Component({
  selector: 'ghips-usuarios',
  imports: [Dialogo, FormsModule, Icono],
  templateUrl: './usuarios.html',
  styleUrls: ['./usuarios.css', './formulario.css'],
})
export class Usuarios {
  private readonly api = inject(Api);

  protected readonly roles: { id: Rol; texto: string }[] = [
    { id: 'Quiosco', texto: 'Quiosco: tablet donde se registran los pacientes' },
    { id: 'Personal', texto: 'Personal: registra pacientes y ve la sala de espera' },
    { id: 'Administrador', texto: 'Administrador: además maneja los usuarios' },
  ];

  protected readonly usuarios = signal<Usuario[] | null>(null);
  protected readonly errorLista = signal('');

  protected readonly ventana = signal<Ventana | null>(null);
  protected readonly nombreUsuario = signal('');
  protected readonly nombreCompleto = signal('');
  protected readonly rol = signal<Rol>('Personal');
  protected readonly activo = signal(true);
  protected readonly clave = signal('');
  protected readonly error = signal('');
  protected readonly enviando = signal(false);

  constructor() {
    void this.cargar();
  }

  protected abrir(ventana: Ventana): void {
    const usuario = ventana.tipo === 'crear' ? null : ventana.usuario;
    this.nombreUsuario.set(usuario?.nombreUsuario ?? '');
    this.nombreCompleto.set(usuario?.nombreCompleto ?? '');
    this.rol.set(usuario?.rol ?? 'Personal');
    this.activo.set(usuario?.activo ?? true);
    this.clave.set('');
    this.error.set('');
    this.ventana.set(ventana);
  }

  protected async guardar(): Promise<void> {
    const ventana = this.ventana()!;
    this.enviando.set(true);
    this.error.set('');
    try {
      switch (ventana.tipo) {
        case 'crear':
          await this.api.crearUsuario({
            nombreUsuario: this.nombreUsuario(),
            nombreCompleto: this.nombreCompleto(),
            clave: this.clave(),
            rol: this.rol(),
          });
          break;
        case 'editar':
          await this.api.actualizarUsuario(ventana.usuario.idUsuario, {
            nombreCompleto: this.nombreCompleto(),
            rol: this.rol(),
            activo: this.activo(),
          });
          break;
        case 'clave':
          await this.api.restablecerClave(ventana.usuario.idUsuario, this.clave());
          break;
      }
      this.ventana.set(null);
      await this.cargar();
    } catch (error) {
      this.error.set(mensajeDeError(error));
    } finally {
      this.enviando.set(false);
    }
  }

  protected fecha(utc: string | null): string {
    return utc
      ? new Date(utc).toLocaleString('es-CO', { dateStyle: 'medium', timeStyle: 'short' })
      : 'Nunca';
  }

  private async cargar(): Promise<void> {
    try {
      this.usuarios.set(await this.api.listarUsuarios());
      this.errorLista.set('');
    } catch (error) {
      this.errorLista.set(mensajeDeError(error));
    }
  }
}
