import { Pipe, PipeTransform } from '@angular/core';
import { EstadoTicket } from '../../core/modelos/ticket.modelo';
import { ETIQUETAS_ESTADO } from '../utilidades/etiquetas';

@Pipe({ name: 'etiquetaEstado' })
export class EtiquetaEstadoPipe implements PipeTransform {
  transform(estado: EstadoTicket | null | undefined): string {
    return estado ? (ETIQUETAS_ESTADO[estado] ?? estado) : '';
  }
}
