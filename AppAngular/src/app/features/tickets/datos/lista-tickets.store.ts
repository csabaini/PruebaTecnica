import { DestroyRef, Injectable, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Subject, catchError, distinctUntilChanged, merge, map, of, switchMap, tap } from 'rxjs';
import { ErrorApi } from '../../../core/errores/error-api';
import { comoErrorApi } from '../../../core/errores/traductor-errores';
import { FILTROS_POR_DEFECTO, FiltrosTickets, ResultadoPaginado, Ticket } from '../../../core/modelos/ticket.modelo';
import { TicketsService } from '../../../core/servicios/tickets.service';
import { sonFiltrosIguales } from './filtros-url';

type Respuesta = { resultado: ResultadoPaginado<Ticket> } | { error: ErrorApi };

@Injectable()
export class ListaTicketsStore {
  private readonly ticketsService = inject(TicketsService);
  private readonly destroyRef = inject(DestroyRef);

  private readonly filtros$ = new Subject<FiltrosTickets>();
  private readonly recargar$ = new Subject<void>();

  private readonly estadoFiltros = signal<FiltrosTickets>(FILTROS_POR_DEFECTO);
  private readonly estadoResultado = signal<ResultadoPaginado<Ticket> | null>(null);
  private readonly estadoCargando = signal(false);
  private readonly estadoError = signal<ErrorApi | null>(null);

  readonly filtros = this.estadoFiltros.asReadonly();
  readonly resultado = this.estadoResultado.asReadonly();
  readonly cargando = this.estadoCargando.asReadonly();
  readonly error = this.estadoError.asReadonly();

  readonly tickets = computed(() => this.estadoResultado()?.items ?? []);
  readonly primeraCarga = computed(() => this.estadoCargando() && this.estadoResultado() === null);
  readonly sinResultados = computed(() => !this.estadoCargando() && this.estadoResultado()?.totalCount === 0);
  readonly paginaFueraDeRango = computed(() => {
    const resultado = this.estadoResultado();
    return !!resultado && resultado.totalCount > 0 && resultado.items.length === 0;
  });
  readonly hayFiltrosActivos = computed(() => {
    const filtros = this.estadoFiltros();
    return filtros.status !== null || filtros.priority !== null || filtros.q.trim() !== '';
  });

  constructor() {
    const cambiosDeFiltros$ = this.filtros$.pipe(distinctUntilChanged(sonFiltrosIguales));
    const recargas$ = this.recargar$.pipe(map(() => this.estadoFiltros()));

    merge(cambiosDeFiltros$, recargas$)
      .pipe(
        tap((filtros) => {
          this.estadoFiltros.set(filtros);
          this.estadoCargando.set(true);
          this.estadoError.set(null);
        }),
        switchMap((filtros) =>
          this.ticketsService.buscar(filtros).pipe(
            map((resultado): Respuesta => ({ resultado })),
            catchError((error: unknown) => of<Respuesta>({ error: comoErrorApi(error) })),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((respuesta) => {
        this.estadoCargando.set(false);
        if ('resultado' in respuesta) {
          this.estadoResultado.set(respuesta.resultado);
        } else {
          this.estadoError.set(respuesta.error);
        }
      });
  }

  aplicarFiltros(filtros: FiltrosTickets): void {
    this.filtros$.next(filtros);
  }

  recargar(): void {
    this.recargar$.next();
  }
}
