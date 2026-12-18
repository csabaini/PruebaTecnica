import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { NotificacionesService } from '../servicios/notificaciones.service';
import { SesionUsuarioService } from '../servicios/sesion-usuario.service';

@Component({
  selector: 'app-selector-usuario',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    @if (editando()) {
      <form class="d-flex gap-2 align-items-start" (submit)="guardar($event, correo.value)" novalidate>
        <div>
          <label for="correoUsuario" class="visually-hidden">Correo con el que trabajas</label>
          <input
            #correo
            id="correoUsuario"
            type="email"
            class="form-control form-control-sm"
            [class.is-invalid]="invalido()"
            [value]="sesion.correo()"
            autocomplete="email"
            aria-describedby="ayudaCorreoUsuario"
            (input)="invalido.set(false)"
            (keydown.escape)="editando.set(false)"
          />
          <div id="ayudaCorreoUsuario" class="invalid-feedback">Escribe un correo válido.</div>
        </div>
        <button type="submit" class="btn btn-sm btn-light">Usar</button>
        <button type="button" class="btn btn-sm btn-outline-light" (click)="editando.set(false)">Cancelar</button>
      </form>
    } @else {
      <div class="d-flex align-items-center gap-2 text-white">
        <i class="bi bi-person-circle fs-5" aria-hidden="true"></i>
        <span class="small">
          <span class="visually-hidden">Trabajas como </span>
          <span class="fw-semibold">{{ sesion.correo() }}</span>
        </span>
        <button
          type="button"
          class="btn btn-sm btn-outline-light"
          (click)="editando.set(true)"
          aria-label="Cambiar usuario"
        >
          Cambiar
        </button>
      </div>
    }
  `,
})
export class SelectorUsuario {
  protected readonly sesion = inject(SesionUsuarioService);
  private readonly notificaciones = inject(NotificacionesService);

  protected readonly editando = signal(false);
  protected readonly invalido = signal(false);

  protected guardar(evento: Event, valor: string): void {
    evento.preventDefault();
    if (!this.sesion.cambiarCorreo(valor)) {
      this.invalido.set(true);
      return;
    }
    this.editando.set(false);
    this.notificaciones.info(`Ahora trabajas como ${this.sesion.correo()}.`);
  }
}
