import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { PrioridadTicket } from '../../core/modelos/ticket.modelo';
import { EtiquetaPrioridadPipe } from '../pipes/etiqueta-prioridad.pipe';

const NIVELES: Record<PrioridadTicket, number> = { Low: 1, Medium: 2, High: 3, Critical: 4 };

@Component({
  selector: 'app-insignia-prioridad',
  imports: [EtiquetaPrioridadPipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <span class="insignia" [class]="'insignia-prioridad-' + prioridad().toLowerCase()">
      <span class="barras" aria-hidden="true">
        @for (barra of [1, 2, 3, 4]; track barra) {
          <span class="barra" [class.llena]="barra <= nivel()"></span>
        }
      </span>
      {{ prioridad() | etiquetaPrioridad }}
    </span>
  `,
})
export class InsigniaPrioridad {
  readonly prioridad = input.required<PrioridadTicket>();
  protected readonly nivel = computed(() => NIVELES[this.prioridad()]);
}
