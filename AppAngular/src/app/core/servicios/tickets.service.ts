import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { entorno } from '../../../entornos/entorno';
import {
  Comentario,
  CrearComentarioSolicitud,
  CrearTicketSolicitud,
  EstadoTicket,
  FiltrosTickets,
  ResultadoPaginado,
  Ticket,
} from '../modelos/ticket.modelo';

@Injectable({ providedIn: 'root' })
export class TicketsService {
  private readonly http = inject(HttpClient);
  private readonly urlBase = `${entorno.urlApi}/api/tickets`;

  buscar(filtros: FiltrosTickets): Observable<ResultadoPaginado<Ticket>> {
    let parametros = new HttpParams()
      .set('page', filtros.page)
      .set('pageSize', filtros.pageSize)
      .set('sortBy', filtros.sortBy)
      .set('sortDirection', filtros.sortDirection);

    if (filtros.status) {
      parametros = parametros.set('status', filtros.status);
    }
    if (filtros.priority) {
      parametros = parametros.set('priority', filtros.priority);
    }
    if (filtros.q.trim()) {
      parametros = parametros.set('q', filtros.q.trim());
    }

    return this.http.get<ResultadoPaginado<Ticket>>(this.urlBase, { params: parametros });
  }

  obtenerPorId(id: string): Observable<Ticket> {
    return this.http.get<Ticket>(`${this.urlBase}/${encodeURIComponent(id)}`);
  }

  crear(solicitud: CrearTicketSolicitud): Observable<Ticket> {
    return this.http.post<Ticket>(this.urlBase, solicitud);
  }

  cambiarEstado(id: string, estado: EstadoTicket): Observable<Ticket> {
    return this.http.patch<Ticket>(`${this.urlBase}/${encodeURIComponent(id)}/status`, { status: estado });
  }

  listarComentarios(id: string): Observable<Comentario[]> {
    return this.http.get<Comentario[]>(`${this.urlBase}/${encodeURIComponent(id)}/comments`);
  }

  agregarComentario(id: string, solicitud: CrearComentarioSolicitud): Observable<Comentario> {
    return this.http.post<Comentario>(`${this.urlBase}/${encodeURIComponent(id)}/comments`, solicitud);
  }
}
