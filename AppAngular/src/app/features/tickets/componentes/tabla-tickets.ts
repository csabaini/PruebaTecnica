import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Ticket } from '../../../core/modelos/ticket.modelo';
import { InsigniaEstado } from '../../../shared/componentes/insignia-estado';
import { InsigniaPrioridad } from '../../../shared/componentes/insignia-prioridad';
import { FechaRelativaPipe } from '../../../shared/pipes/fecha-relativa.pipe';

@Component({
  selector: 'app-tabla-tickets',
  imports: [RouterLink, DatePipe, InsigniaEstado, InsigniaPrioridad, FechaRelativaPipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './tabla-tickets.html',
})
export class TablaTickets {
  readonly tickets = input.required<Ticket[]>();
}
