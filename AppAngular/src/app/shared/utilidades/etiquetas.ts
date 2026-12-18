import { EstadoTicket, PrioridadTicket } from '../../core/modelos/ticket.modelo';

export const ETIQUETAS_ESTADO: Record<EstadoTicket, string> = {
  Open: 'Abierto',
  InProgress: 'En progreso',
  Resolved: 'Resuelto',
  Closed: 'Cerrado',
};

export const ETIQUETAS_PRIORIDAD: Record<PrioridadTicket, string> = {
  Low: 'Baja',
  Medium: 'Media',
  High: 'Alta',
  Critical: 'Crítica',
};

export interface AccionEstado {
  destino: EstadoTicket;
  texto: string;
  icono: string;
  estilo: string;
  requiereConfirmacion: boolean;
}

export function accionParaTransicion(origen: EstadoTicket, destino: EstadoTicket): AccionEstado {
  switch (destino) {
    case 'InProgress':
      return {
        destino,
        texto: origen === 'Resolved' ? 'Reabrir' : 'Iniciar atención',
        icono: origen === 'Resolved' ? 'bi-arrow-counterclockwise' : 'bi-play-fill',
        estilo: 'btn-primary',
        requiereConfirmacion: false,
      };
    case 'Resolved':
      return {
        destino,
        texto: 'Marcar como resuelto',
        icono: 'bi-check2-circle',
        estilo: 'btn-success',
        requiereConfirmacion: false,
      };
    case 'Closed':
      return {
        destino,
        texto: 'Cerrar ticket',
        icono: 'bi-lock-fill',
        estilo: 'btn-outline-danger',
        requiereConfirmacion: true,
      };
    default:
      return {
        destino,
        texto: 'Devolver a abierto',
        icono: 'bi-arrow-left',
        estilo: 'btn-outline-secondary',
        requiereConfirmacion: false,
      };
  }
}
