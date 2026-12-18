import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';

@Component({
  selector: 'app-paginador',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <nav
      class="d-flex flex-column flex-sm-row align-items-center justify-content-between gap-2"
      aria-label="Paginación de tickets"
    >
      <p class="mb-0 small text-body-secondary" aria-live="polite">
        @if (total() > 0) {
          Mostrando {{ desde() }}–{{ hasta() }} de {{ total() }} {{ total() === 1 ? 'ticket' : 'tickets' }}
        }
      </p>
      <div class="d-flex align-items-center gap-2">
        <label class="small text-body-secondary text-nowrap" for="tamanoPagina">Por página</label>
        <select id="tamanoPagina" class="form-select form-select-sm w-auto" (change)="cambiarTamano($event)">
          @for (opcion of opciones; track opcion) {
            <option [value]="opcion" [selected]="opcion === tamano()">{{ opcion }}</option>
          }
        </select>
        <ul class="pagination pagination-sm mb-0">
          <li class="page-item" [class.disabled]="pagina() <= 1">
            <button
              type="button"
              class="page-link"
              (click)="irA(pagina() - 1)"
              [disabled]="pagina() <= 1"
              aria-label="Página anterior"
            >
              <i class="bi bi-chevron-left" aria-hidden="true"></i>
            </button>
          </li>
          <li class="page-item active" aria-current="page">
            <span class="page-link">{{ pagina() }} / {{ totalPaginas() || 1 }}</span>
          </li>
          <li class="page-item" [class.disabled]="pagina() >= totalPaginas()">
            <button
              type="button"
              class="page-link"
              (click)="irA(pagina() + 1)"
              [disabled]="pagina() >= totalPaginas()"
              aria-label="Página siguiente"
            >
              <i class="bi bi-chevron-right" aria-hidden="true"></i>
            </button>
          </li>
        </ul>
      </div>
    </nav>
  `,
})
export class Paginador {
  readonly pagina = input.required<number>();
  readonly tamano = input.required<number>();
  readonly total = input.required<number>();
  readonly totalPaginas = input.required<number>();
  readonly cambioPagina = output<number>();
  readonly cambioTamano = output<number>();

  protected readonly opciones = [5, 10, 20, 50];
  protected readonly desde = computed(() => (this.pagina() - 1) * this.tamano() + 1);
  protected readonly hasta = computed(() => Math.min(this.pagina() * this.tamano(), this.total()));

  protected irA(pagina: number): void {
    if (pagina >= 1 && pagina <= this.totalPaginas()) {
      this.cambioPagina.emit(pagina);
    }
  }

  protected cambiarTamano(evento: Event): void {
    this.cambioTamano.emit(Number((evento.target as HTMLSelectElement).value));
  }
}
