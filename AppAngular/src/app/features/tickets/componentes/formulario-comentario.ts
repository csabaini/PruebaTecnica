import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { REGLAS_TICKET } from '../../../core/modelos/ticket.modelo';
import { mensajeDeValidacion } from '../../../shared/utilidades/mensajes-validacion';
import { longitudSinEspacios } from '../../../shared/utilidades/validadores';

@Component({
  selector: 'app-formulario-comentario',
  imports: [ReactiveFormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <form (submit)="enviar($event)" novalidate>
      <label for="nuevoComentario" class="form-label fw-semibold">Agregar comentario</label>
      <textarea
        id="nuevoComentario"
        class="form-control"
        rows="3"
        [formControl]="texto"
        [class.is-invalid]="mensajeError()"
        [attr.aria-invalid]="!!mensajeError()"
        aria-describedby="ayudaComentario errorComentario"
        [attr.maxlength]="reglas.comentarioMaximo"
        placeholder="Escribe una actualización, una pregunta o la solución aplicada"
      ></textarea>
      <div class="d-flex justify-content-between">
        <div id="ayudaComentario" class="form-text">
          Entre {{ reglas.comentarioMinimo }} y {{ reglas.comentarioMaximo }} caracteres.
        </div>
        <div class="form-text" aria-hidden="true">{{ texto.value.length }}/{{ reglas.comentarioMaximo }}</div>
      </div>
      <div id="errorComentario" class="invalid-feedback" [class.d-block]="mensajeError()">{{ mensajeError() }}</div>
      <div class="d-flex justify-content-end mt-2">
        <button type="submit" class="btn btn-primary" [disabled]="enviando()" [attr.aria-busy]="enviando()">
          @if (enviando()) {
            <span class="spinner-border spinner-border-sm" aria-hidden="true"></span> Enviando…
          } @else {
            <i class="bi bi-chat-left-text" aria-hidden="true"></i> Comentar
          }
        </button>
      </div>
    </form>
  `,
})
export class FormularioComentario {
  readonly enviando = input(false);
  readonly comentar = output<string>();

  protected readonly reglas = REGLAS_TICKET;
  readonly texto = new FormControl('', {
    nonNullable: true,
    validators: [
      Validators.required,
      longitudSinEspacios(REGLAS_TICKET.comentarioMinimo, REGLAS_TICKET.comentarioMaximo),
    ],
  });

  protected mensajeError(): string | null {
    return mensajeDeValidacion(this.texto, 'El comentario');
  }

  protected enviar(evento: Event): void {
    evento.preventDefault();
    if (this.texto.invalid) {
      this.texto.markAsTouched();
      document.getElementById('nuevoComentario')?.focus();
      return;
    }
    this.comentar.emit(this.texto.value.trim());
  }

  reiniciar(): void {
    this.texto.reset('');
  }

  mostrarErrorDelServidor(mensaje: string): void {
    this.texto.setErrors({ servidor: mensaje });
    this.texto.markAsTouched();
  }
}
