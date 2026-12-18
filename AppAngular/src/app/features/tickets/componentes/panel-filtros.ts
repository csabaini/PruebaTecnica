import { ChangeDetectionStrategy, Component, DestroyRef, effect, inject, input, output } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { debounceTime, distinctUntilChanged, map } from 'rxjs';
import {
  CampoOrdenTicket,
  DireccionOrden,
  ESTADOS_TICKET,
  EstadoTicket,
  FiltrosTickets,
  PRIORIDADES_TICKET,
  PrioridadTicket,
  REGLAS_TICKET,
} from '../../../core/modelos/ticket.modelo';
import { EtiquetaEstadoPipe } from '../../../shared/pipes/etiqueta-estado.pipe';
import { EtiquetaPrioridadPipe } from '../../../shared/pipes/etiqueta-prioridad.pipe';

interface OpcionOrden {
  valor: string;
  texto: string;
}

const OPCIONES_ORDEN: OpcionOrden[] = [
  { valor: 'CreatedAt:Desc', texto: 'Más recientes' },
  { valor: 'CreatedAt:Asc', texto: 'Más antiguos' },
  { valor: 'Priority:Desc', texto: 'Mayor prioridad' },
  { valor: 'UpdatedAt:Desc', texto: 'Actualizados recientemente' },
  { valor: 'Title:Asc', texto: 'Título (A-Z)' },
];

@Component({
  selector: 'app-panel-filtros',
  imports: [ReactiveFormsModule, EtiquetaEstadoPipe, EtiquetaPrioridadPipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './panel-filtros.html',
})
export class PanelFiltros {
  readonly filtros = input.required<FiltrosTickets>();
  readonly hayFiltrosActivos = input(false);
  readonly cambio = output<Partial<FiltrosTickets>>();
  readonly limpiar = output<void>();

  protected readonly estados = ESTADOS_TICKET;
  protected readonly prioridades = PRIORIDADES_TICKET;
  protected readonly opcionesOrden = OPCIONES_ORDEN;
  protected readonly busquedaMaxima = REGLAS_TICKET.busquedaMaxima;

  protected readonly busqueda = new FormControl('', { nonNullable: true });
  protected readonly estado = new FormControl<EstadoTicket | ''>('', { nonNullable: true });
  protected readonly prioridad = new FormControl<PrioridadTicket | ''>('', { nonNullable: true });
  protected readonly orden = new FormControl('CreatedAt:Desc', { nonNullable: true });

  constructor() {
    const destroyRef = inject(DestroyRef);

    effect(() => {
      const filtros = this.filtros();
      this.busqueda.setValue(filtros.q, { emitEvent: false });
      this.estado.setValue(filtros.status ?? '', { emitEvent: false });
      this.prioridad.setValue(filtros.priority ?? '', { emitEvent: false });
      this.orden.setValue(`${filtros.sortBy}:${filtros.sortDirection}`, { emitEvent: false });
    });

    this.busqueda.valueChanges
      .pipe(
        map((texto) => texto.trim()),
        debounceTime(350),
        distinctUntilChanged(),
        takeUntilDestroyed(destroyRef),
      )
      .subscribe((q) => this.cambio.emit({ q }));

    this.estado.valueChanges
      .pipe(takeUntilDestroyed(destroyRef))
      .subscribe((valor) => this.cambio.emit({ status: valor || null }));

    this.prioridad.valueChanges
      .pipe(takeUntilDestroyed(destroyRef))
      .subscribe((valor) => this.cambio.emit({ priority: valor || null }));

    this.orden.valueChanges.pipe(takeUntilDestroyed(destroyRef)).subscribe((valor) => {
      const [sortBy, sortDirection] = valor.split(':') as [CampoOrdenTicket, DireccionOrden];
      this.cambio.emit({ sortBy, sortDirection });
    });
  }

  protected limpiarBusqueda(): void {
    this.busqueda.setValue('');
  }
}
