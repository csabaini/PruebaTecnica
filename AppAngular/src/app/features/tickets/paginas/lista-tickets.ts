import { ChangeDetectionStrategy, Component, DestroyRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { map } from 'rxjs';
import { FILTROS_POR_DEFECTO, FiltrosTickets } from '../../../core/modelos/ticket.modelo';
import { Esqueleto } from '../../../shared/componentes/esqueleto';
import { EstadoVacio } from '../../../shared/componentes/estado-vacio';
import { MensajeError } from '../../../shared/componentes/mensaje-error';
import { Paginador } from '../../../shared/componentes/paginador';
import { PanelFiltros } from '../componentes/panel-filtros';
import { TablaTickets } from '../componentes/tabla-tickets';
import { filtrosAUrl, filtrosDesdeUrl } from '../datos/filtros-url';
import { ListaTicketsStore } from '../datos/lista-tickets.store';

@Component({
  selector: 'app-lista-tickets',
  imports: [RouterLink, PanelFiltros, TablaTickets, Paginador, Esqueleto, EstadoVacio, MensajeError],
  providers: [ListaTicketsStore],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './lista-tickets.html',
})
export class ListaTickets {
  protected readonly store = inject(ListaTicketsStore);
  private readonly router = inject(Router);
  private readonly ruta = inject(ActivatedRoute);

  constructor() {
    this.ruta.queryParamMap
      .pipe(map(filtrosDesdeUrl), takeUntilDestroyed(inject(DestroyRef)))
      .subscribe((filtros) => this.store.aplicarFiltros(filtros));
  }

  protected actualizarFiltros(cambios: Partial<FiltrosTickets>): void {
    const reiniciarPagina = !('page' in cambios);
    const nuevos: FiltrosTickets = {
      ...this.store.filtros(),
      ...cambios,
      page: reiniciarPagina ? 1 : (cambios.page ?? 1),
    };
    this.navegar(nuevos);
  }

  protected limpiarFiltros(): void {
    this.navegar({ ...FILTROS_POR_DEFECTO, pageSize: this.store.filtros().pageSize });
  }

  private navegar(filtros: FiltrosTickets): void {
    void this.router.navigate([], { relativeTo: this.ruta, queryParams: filtrosAUrl(filtros) });
  }
}
