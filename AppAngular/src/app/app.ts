import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Encabezado } from './core/layout/encabezado';
import { ContenedorNotificaciones } from './shared/componentes/contenedor-notificaciones';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Encabezado, ContenedorNotificaciones],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <a class="saltar-contenido" href="#contenido">Saltar al contenido</a>
    <app-encabezado />
    <main id="contenido" class="container-lg py-4" tabindex="-1">
      <router-outlet />
    </main>
    <footer class="container-lg pb-4 small text-body-secondary">
      Examen técnico Tecnova · Mesa de Ayuda · Angular
    </footer>
    <app-contenedor-notificaciones />
  `,
})
export class App {}
