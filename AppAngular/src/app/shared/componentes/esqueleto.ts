import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

@Component({
  selector: 'app-esqueleto',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: { role: 'status', 'aria-live': 'polite' },
  template: `
    <span class="visually-hidden">{{ texto() }}</span>
    @for (fila of filasArray(); track fila) {
      <div class="esqueleto-fila" aria-hidden="true">
        @for (columna of columnasArray(); track columna) {
          <span class="esqueleto-bloque" [style.flex-grow]="columna === 0 ? 3 : 1"></span>
        }
      </div>
    }
  `,
})
export class Esqueleto {
  readonly filas = input(5);
  readonly columnas = input(4);
  readonly texto = input('Cargando información…');

  protected readonly filasArray = computed(() => Array.from({ length: this.filas() }, (_, indice) => indice));
  protected readonly columnasArray = computed(() => Array.from({ length: this.columnas() }, (_, indice) => indice));
}
