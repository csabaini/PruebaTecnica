import { Injectable, computed, signal } from '@angular/core';
import { entorno } from '../../../entornos/entorno';

const CLAVE_ALMACENAMIENTO = 'mesa-ayuda.usuario';
const PATRON_CORREO = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;

@Injectable({ providedIn: 'root' })
export class SesionUsuarioService {
  private readonly correoActual = signal(this.leerCorreoGuardado());

  readonly correo = this.correoActual.asReadonly();
  readonly nombreCorto = computed(() => this.correoActual().split('@')[0]);

  esCorreoValido(valor: string): boolean {
    return PATRON_CORREO.test(valor.trim()) && valor.trim().length <= 150;
  }

  cambiarCorreo(valor: string): boolean {
    const correo = valor.trim().toLowerCase();
    if (!this.esCorreoValido(correo)) {
      return false;
    }
    this.correoActual.set(correo);
    this.guardar(correo);
    return true;
  }

  private leerCorreoGuardado(): string {
    try {
      const guardado = localStorage.getItem(CLAVE_ALMACENAMIENTO);
      return guardado && PATRON_CORREO.test(guardado) ? guardado : entorno.usuarioPorDefecto;
    } catch {
      return entorno.usuarioPorDefecto;
    }
  }

  private guardar(correo: string): void {
    try {
      localStorage.setItem(CLAVE_ALMACENAMIENTO, correo);
    } catch {
      return;
    }
  }
}
