import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { EstadoVacio } from '../../shared/componentes/estado-vacio';

@Component({
  selector: 'app-pagina-no-encontrada',
  imports: [RouterLink, EstadoVacio],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <h1 class="visually-hidden" tabindex="-1">Página no encontrada</h1>
    <app-estado-vacio
      icono="bi-signpost-split"
      titulo="No encontramos esta página"
      descripcion="La dirección no existe o el ticket fue eliminado. Revisa el enlace o vuelve al listado."
    >
      <a routerLink="/tickets" class="btn btn-primary">
        <i class="bi bi-arrow-left" aria-hidden="true"></i> Volver al listado
      </a>
    </app-estado-vacio>
  `,
})
export class PaginaNoEncontrada {}
