import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { EstadoTicket } from '../../../core/modelos/ticket.modelo';
import { EtiquetaEstadoPipe } from '../../../shared/pipes/etiqueta-estado.pipe';

const FLUJO: EstadoTicket[] = ['Open', 'InProgress', 'Resolved', 'Closed'];

@Component({
  selector: 'app-linea-estados',
  imports: [EtiquetaEstadoPipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <ol class="linea-estados" aria-label="Flujo de estados del ticket">
      @for (estado of flujo; track estado; let indice = $index) {
        <li
          [class.completado]="indice < posicion()"
          [class.actual]="indice === posicion()"
          [attr.aria-current]="indice === posicion() ? 'step' : null"
        >
          <span class="punto" aria-hidden="true"></span>
          <span class="texto">{{ estado | etiquetaEstado }}</span>
        </li>
      }
    </ol>
  `,
})
export class LineaEstados {
  readonly estado = input.required<EstadoTicket>();
  protected readonly flujo = FLUJO;
  protected readonly posicion = computed(() => FLUJO.indexOf(this.estado()));
}
