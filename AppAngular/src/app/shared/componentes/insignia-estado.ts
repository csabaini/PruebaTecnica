import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { EstadoTicket } from '../../core/modelos/ticket.modelo';
import { EtiquetaEstadoPipe } from '../pipes/etiqueta-estado.pipe';

const ICONOS: Record<EstadoTicket, string> = {
  Open: 'bi-circle',
  InProgress: 'bi-hourglass-split',
  Resolved: 'bi-check-circle',
  Closed: 'bi-lock',
};

@Component({
  selector: 'app-insignia-estado',
  imports: [EtiquetaEstadoPipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <span class="insignia" [class]="'insignia-estado-' + estado().toLowerCase()">
      <i class="bi" [class]="icono()" aria-hidden="true"></i>
      {{ estado() | etiquetaEstado }}
    </span>
  `,
})
export class InsigniaEstado {
  readonly estado = input.required<EstadoTicket>();
  protected readonly icono = computed(() => ICONOS[this.estado()]);
}
