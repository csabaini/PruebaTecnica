import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { NotificacionesService, TipoNotificacion } from '../../core/servicios/notificaciones.service';

const ICONOS: Record<TipoNotificacion, string> = {
  exito: 'bi-check-circle-fill text-success',
  error: 'bi-x-circle-fill text-danger',
  aviso: 'bi-exclamation-triangle-fill text-warning',
  info: 'bi-info-circle-fill text-primary',
};

@Component({
  selector: 'app-contenedor-notificaciones',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="toast-container position-fixed bottom-0 end-0 p-3" aria-live="polite" aria-atomic="false">
      @for (notificacion of servicio.notificaciones(); track notificacion.id) {
        <div class="toast show align-items-center" [attr.role]="notificacion.tipo === 'error' ? 'alert' : 'status'">
          <div class="d-flex align-items-start gap-2 p-3">
            <i class="bi" [class]="iconos[notificacion.tipo]" aria-hidden="true"></i>
            <span class="flex-grow-1">{{ notificacion.mensaje }}</span>
            <button
              type="button"
              class="btn-close"
              aria-label="Cerrar notificación"
              (click)="servicio.cerrar(notificacion.id)"
            ></button>
          </div>
        </div>
      }
    </div>
  `,
})
export class ContenedorNotificaciones {
  protected readonly servicio = inject(NotificacionesService);
  protected readonly iconos = ICONOS;
}
