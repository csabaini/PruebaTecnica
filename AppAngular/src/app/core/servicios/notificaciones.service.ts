import { Injectable, signal } from '@angular/core';

export type TipoNotificacion = 'exito' | 'error' | 'aviso' | 'info';

export interface Notificacion {
  id: number;
  tipo: TipoNotificacion;
  mensaje: string;
}

const DURACION_MS: Record<TipoNotificacion, number> = {
  exito: 4000,
  info: 4000,
  aviso: 6000,
  error: 8000,
};

@Injectable({ providedIn: 'root' })
export class NotificacionesService {
  private siguienteId = 1;
  private readonly lista = signal<Notificacion[]>([]);

  readonly notificaciones = this.lista.asReadonly();

  exito(mensaje: string): void {
    this.mostrar('exito', mensaje);
  }

  error(mensaje: string): void {
    this.mostrar('error', mensaje);
  }

  aviso(mensaje: string): void {
    this.mostrar('aviso', mensaje);
  }

  info(mensaje: string): void {
    this.mostrar('info', mensaje);
  }

  cerrar(id: number): void {
    this.lista.update((actuales) => actuales.filter((notificacion) => notificacion.id !== id));
  }

  private mostrar(tipo: TipoNotificacion, mensaje: string): void {
    const id = this.siguienteId++;
    this.lista.update((actuales) => [...actuales.slice(-3), { id, tipo, mensaje }]);
    setTimeout(() => this.cerrar(id), DURACION_MS[tipo]);
  }
}
