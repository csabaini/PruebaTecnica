import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import { EstadoTicket } from '../../../core/modelos/ticket.modelo';
import { DialogoConfirmacion } from '../../../shared/componentes/dialogo-confirmacion';
import { AccionEstado, accionParaTransicion } from '../../../shared/utilidades/etiquetas';

@Component({
  selector: 'app-acciones-estado',
  imports: [DialogoConfirmacion],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (acciones().length > 0) {
      <div class="d-flex flex-wrap gap-2" role="group" aria-label="Cambiar estado del ticket">
        @for (accion of acciones(); track accion.destino) {
          <button
            type="button"
            class="btn"
            [class]="accion.estilo"
            [disabled]="cambiandoA() !== null"
            [attr.aria-busy]="cambiandoA() === accion.destino"
            (click)="seleccionar(accion)"
          >
            @if (cambiandoA() === accion.destino) {
              <span class="spinner-border spinner-border-sm" aria-hidden="true"></span>
            } @else {
              <i class="bi" [class]="accion.icono" aria-hidden="true"></i>
            }
            {{ accion.texto }}
          </button>
        }
      </div>
    } @else {
      <p class="text-body-secondary mb-0">
        <i class="bi bi-lock" aria-hidden="true"></i> Este ticket está cerrado: ya no admite cambios de estado ni
        comentarios.
      </p>
    }

    <app-dialogo-confirmacion
      [abierto]="pendiente() !== null"
      titulo="¿Cerrar el ticket?"
      mensaje="Un ticket cerrado ya no se puede reabrir, editar ni comentar. Esta acción no se puede deshacer."
      textoConfirmar="Sí, cerrar ticket"
      (confirmar)="confirmar()"
      (cancelar)="pendiente.set(null)"
    />
  `,
})
export class AccionesEstado {
  readonly estadoActual = input.required<EstadoTicket>();
  readonly permitidos = input.required<EstadoTicket[]>();
  readonly cambiandoA = input<EstadoTicket | null>(null);
  readonly cambiar = output<EstadoTicket>();

  protected readonly pendiente = signal<AccionEstado | null>(null);
  protected readonly acciones = computed(() =>
    this.permitidos().map((destino) => accionParaTransicion(this.estadoActual(), destino)),
  );

  protected seleccionar(accion: AccionEstado): void {
    if (accion.requiereConfirmacion) {
      this.pendiente.set(accion);
      return;
    }
    this.cambiar.emit(accion.destino);
  }

  protected confirmar(): void {
    const accion = this.pendiente();
    this.pendiente.set(null);
    if (accion) {
      this.cambiar.emit(accion.destino);
    }
  }
}
