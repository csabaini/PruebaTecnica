import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { ErrorApi } from '../../core/errores/error-api';

@Component({
  selector: 'app-mensaje-error',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="alert d-flex gap-3 align-items-start" [class]="claseAlerta()" role="alert">
      <i class="bi fs-4" [class]="icono()" aria-hidden="true"></i>
      <div class="flex-grow-1">
        <h2 class="h6 mb-1">{{ error().titulo }}</h2>
        <p class="mb-0">{{ error().detalle }}</p>
        @if (error().codigoSeguimiento && error().estado >= 500) {
          <p class="small mb-0 mt-1 text-body-secondary">
            Código de seguimiento: <code>{{ error().codigoSeguimiento }}</code>
          </p>
        }
        @if (mostrarReintentar()) {
          <button type="button" class="btn btn-sm btn-outline-dark mt-2" (click)="reintentar.emit()">
            <i class="bi bi-arrow-clockwise" aria-hidden="true"></i> Reintentar
          </button>
        }
      </div>
    </div>
  `,
})
export class MensajeError {
  readonly error = input.required<ErrorApi>();
  readonly mostrarReintentar = input(true);
  readonly reintentar = output<void>();

  protected readonly claseAlerta = computed(() =>
    this.error().tipo === 'validacion' || this.error().tipo === 'conflicto' ? 'alert-warning' : 'alert-danger',
  );

  protected readonly icono = computed(() => {
    switch (this.error().tipo) {
      case 'sin-conexion':
        return 'bi-wifi-off';
      case 'no-encontrado':
        return 'bi-search';
      case 'validacion':
      case 'conflicto':
        return 'bi-exclamation-triangle';
      default:
        return 'bi-x-octagon';
    }
  });
}
