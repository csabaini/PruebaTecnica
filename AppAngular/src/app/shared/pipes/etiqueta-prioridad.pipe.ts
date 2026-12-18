import { Pipe, PipeTransform } from '@angular/core';
import { PrioridadTicket } from '../../core/modelos/ticket.modelo';
import { ETIQUETAS_PRIORIDAD } from '../utilidades/etiquetas';

@Pipe({ name: 'etiquetaPrioridad' })
export class EtiquetaPrioridadPipe implements PipeTransform {
  transform(prioridad: PrioridadTicket | null | undefined): string {
    return prioridad ? (ETIQUETAS_PRIORIDAD[prioridad] ?? prioridad) : '';
  }
}
