import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, Subscription, tap } from 'rxjs';
import { ErrorApi } from '../../../core/errores/error-api';
import { comoErrorApi } from '../../../core/errores/traductor-errores';
import { Comentario, EstadoTicket, Ticket } from '../../../core/modelos/ticket.modelo';
import { TicketsService } from '../../../core/servicios/tickets.service';

@Injectable()
export class DetalleTicketStore {
  private readonly ticketsService = inject(TicketsService);
  private suscripcionTicket?: Subscription;
  private suscripcionComentarios?: Subscription;

  private readonly estadoTicket = signal<Ticket | null>(null);
  private readonly estadoCargandoTicket = signal(false);
  private readonly estadoErrorTicket = signal<ErrorApi | null>(null);
  private readonly estadoComentarios = signal<Comentario[]>([]);
  private readonly estadoCargandoComentarios = signal(false);
  private readonly estadoErrorComentarios = signal<ErrorApi | null>(null);
  private readonly estadoCambiandoA = signal<EstadoTicket | null>(null);

  readonly ticket = this.estadoTicket.asReadonly();
  readonly cargandoTicket = this.estadoCargandoTicket.asReadonly();
  readonly errorTicket = this.estadoErrorTicket.asReadonly();
  readonly comentarios = this.estadoComentarios.asReadonly();
  readonly cargandoComentarios = this.estadoCargandoComentarios.asReadonly();
  readonly errorComentarios = this.estadoErrorComentarios.asReadonly();
  readonly cambiandoA = this.estadoCambiandoA.asReadonly();

  readonly noEncontrado = computed(() => this.estadoErrorTicket()?.tipo === 'no-encontrado');
  readonly estaCerrado = computed(() => this.estadoTicket()?.status === 'Closed');

  cargar(id: string): void {
    this.cargarTicket(id);
    this.cargarComentarios(id);
  }

  cargarTicket(id: string): void {
    this.suscripcionTicket?.unsubscribe();
    this.estadoCargandoTicket.set(true);
    this.estadoErrorTicket.set(null);

    this.suscripcionTicket = this.ticketsService.obtenerPorId(id).subscribe({
      next: (ticket) => {
        this.estadoTicket.set(ticket);
        this.estadoCargandoTicket.set(false);
      },
      error: (error: unknown) => {
        this.estadoTicket.set(null);
        this.estadoErrorTicket.set(comoErrorApi(error));
        this.estadoCargandoTicket.set(false);
      },
    });
  }

  cargarComentarios(id: string): void {
    this.suscripcionComentarios?.unsubscribe();
    this.estadoCargandoComentarios.set(true);
    this.estadoErrorComentarios.set(null);

    this.suscripcionComentarios = this.ticketsService.listarComentarios(id).subscribe({
      next: (comentarios) => {
        this.estadoComentarios.set(comentarios);
        this.estadoCargandoComentarios.set(false);
      },
      error: (error: unknown) => {
        this.estadoErrorComentarios.set(comoErrorApi(error));
        this.estadoCargandoComentarios.set(false);
      },
    });
  }

  cambiarEstado(destino: EstadoTicket): Observable<Ticket> {
    const ticket = this.estadoTicket();
    if (!ticket) {
      throw new Error('No hay un ticket cargado.');
    }

    this.estadoCambiandoA.set(destino);
    return this.ticketsService.cambiarEstado(ticket.id, destino).pipe(
      tap({
        next: (actualizado) => {
          this.estadoTicket.set(actualizado);
          this.estadoCambiandoA.set(null);
        },
        error: () => this.estadoCambiandoA.set(null),
      }),
    );
  }

  agregarComentario(texto: string): Observable<Comentario> {
    const ticket = this.estadoTicket();
    if (!ticket) {
      throw new Error('No hay un ticket cargado.');
    }

    return this.ticketsService
      .agregarComentario(ticket.id, { text: texto })
      .pipe(tap((comentario) => this.estadoComentarios.update((actuales) => [...actuales, comentario])));
  }

  destruir(): void {
    this.suscripcionTicket?.unsubscribe();
    this.suscripcionComentarios?.unsubscribe();
  }
}
