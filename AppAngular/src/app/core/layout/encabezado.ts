import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { IndicadorCargaService } from '../servicios/indicador-carga.service';
import { SelectorUsuario } from './selector-usuario';

@Component({
  selector: 'app-encabezado',
  imports: [RouterLink, RouterLinkActive, SelectorUsuario],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <header class="encabezado bg-primary-subtle-dark">
      <div class="container-lg d-flex flex-wrap align-items-center justify-content-between gap-2 py-2">
        <a routerLink="/tickets" class="marca text-white text-decoration-none d-flex align-items-center gap-2">
          <i class="bi bi-life-preserver fs-4" aria-hidden="true"></i>
          <span class="fw-bold">Mesa de Ayuda</span>
        </a>
        <nav aria-label="Navegación principal" class="order-3 order-md-2">
          <ul class="nav gap-1">
            <li class="nav-item">
              <a
                class="nav-link text-white"
                routerLink="/tickets"
                routerLinkActive="activo"
                [routerLinkActiveOptions]="{ exact: true }"
                ariaCurrentWhenActive="page"
              >
                <i class="bi bi-list-ul" aria-hidden="true"></i> Tickets
              </a>
            </li>
            <li class="nav-item">
              <a
                class="nav-link text-white"
                routerLink="/tickets/nuevo"
                routerLinkActive="activo"
                ariaCurrentWhenActive="page"
              >
                <i class="bi bi-plus-circle" aria-hidden="true"></i> Nuevo ticket
              </a>
            </li>
          </ul>
        </nav>
        <div class="order-2 order-md-3">
          <app-selector-usuario />
        </div>
      </div>
      <div
        class="barra-carga"
        [class.activa]="carga.cargando()"
        role="progressbar"
        aria-label="Cargando"
        [attr.aria-hidden]="!carga.cargando()"
      ></div>
    </header>
  `,
})
export class Encabezado {
  protected readonly carga = inject(IndicadorCargaService);
}
