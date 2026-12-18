import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-estado-vacio',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="estado-vacio text-center py-5 px-3">
      <i class="bi display-5 text-body-tertiary" [class]="icono()" aria-hidden="true"></i>
      <h2 class="h5 mt-3">{{ titulo() }}</h2>
      <p class="text-body-secondary mb-3">{{ descripcion() }}</p>
      <ng-content />
    </div>
  `,
})
export class EstadoVacio {
  readonly titulo = input.required<string>();
  readonly descripcion = input('');
  readonly icono = input('bi-inbox');
}
