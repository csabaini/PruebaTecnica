import { Routes } from '@angular/router';
import { PaginaNoEncontrada } from './core/paginas/pagina-no-encontrada';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'tickets' },
  {
    path: 'tickets',
    loadChildren: () => import('./features/tickets/tickets.routes').then((modulo) => modulo.RUTAS_TICKETS),
  },
  { path: 'no-encontrado', title: 'Página no encontrada · Mesa de Ayuda', component: PaginaNoEncontrada },
  { path: '**', title: 'Página no encontrada · Mesa de Ayuda', component: PaginaNoEncontrada },
];
