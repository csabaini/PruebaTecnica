import { Routes } from '@angular/router';
import { idTicketValidoGuard } from '../../core/guardas/id-ticket-valido.guard';

export const RUTAS_TICKETS: Routes = [
  {
    path: '',
    title: 'Tickets · Mesa de Ayuda',
    loadComponent: () => import('./paginas/lista-tickets').then((modulo) => modulo.ListaTickets),
  },
  {
    path: 'nuevo',
    title: 'Nuevo ticket · Mesa de Ayuda',
    loadComponent: () => import('./paginas/crear-ticket').then((modulo) => modulo.CrearTicket),
  },
  {
    path: ':id',
    title: 'Detalle del ticket · Mesa de Ayuda',
    canMatch: [idTicketValidoGuard],
    loadComponent: () => import('./paginas/detalle-ticket').then((modulo) => modulo.DetalleTicket),
  },
];
