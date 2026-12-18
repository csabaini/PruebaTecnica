import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Comentario } from '../../../core/modelos/ticket.modelo';
import { FechaRelativaPipe } from '../../../shared/pipes/fecha-relativa.pipe';

@Component({
  selector: 'app-lista-comentarios',
  imports: [DatePipe, FechaRelativaPipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <ol class="list-unstyled mb-0 comentarios" aria-live="polite">
      @for (comentario of comentarios(); track comentario.id) {
        <li class="comentario d-flex gap-3">
          <span class="avatar" aria-hidden="true">{{ iniciales(comentario.createdByName) }}</span>
          <div class="flex-grow-1 min-w-0">
            <div class="d-flex flex-wrap gap-2 align-items-baseline">
              <span class="fw-semibold">{{ comentario.createdByName }}</span>
              <span class="small text-body-secondary">{{ comentario.createdBy }}</span>
              <time
                class="small text-body-secondary ms-auto"
                [attr.datetime]="comentario.createdAt"
                [title]="comentario.createdAt | date: 'medium'"
              >
                {{ comentario.createdAt | fechaRelativa }}
              </time>
            </div>
            <p class="mb-0 texto-comentario">{{ comentario.text }}</p>
          </div>
        </li>
      }
    </ol>
  `,
})
export class ListaComentarios {
  readonly comentarios = input.required<Comentario[]>();

  protected iniciales(nombre: string): string {
    return nombre
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map((parte) => parte[0]?.toUpperCase() ?? '')
      .join('');
  }
}
