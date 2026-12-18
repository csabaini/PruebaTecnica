import { ChangeDetectionStrategy, Component, ElementRef, effect, input, output, viewChild } from '@angular/core';

@Component({
  selector: 'app-dialogo-confirmacion',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <dialog
      #dialogo
      class="dialogo"
      aria-labelledby="tituloDialogo"
      aria-describedby="mensajeDialogo"
      (close)="alCerrar()"
    >
      <h2 id="tituloDialogo" class="h5">{{ titulo() }}</h2>
      <p id="mensajeDialogo" class="text-body-secondary">{{ mensaje() }}</p>
      <div class="d-flex justify-content-end gap-2">
        <button type="button" class="btn btn-outline-secondary" (click)="dialogo.close()" autofocus>Cancelar</button>
        <button type="button" class="btn btn-danger" (click)="aceptar()">{{ textoConfirmar() }}</button>
      </div>
    </dialog>
  `,
})
export class DialogoConfirmacion {
  readonly abierto = input(false);
  readonly titulo = input.required<string>();
  readonly mensaje = input.required<string>();
  readonly textoConfirmar = input('Confirmar');
  readonly confirmar = output<void>();
  readonly cancelar = output<void>();

  private readonly dialogo = viewChild.required<ElementRef<HTMLDialogElement>>('dialogo');
  private confirmado = false;

  constructor() {
    effect(() => {
      const elemento = this.dialogo().nativeElement;
      if (this.abierto() && !elemento.open) {
        this.confirmado = false;
        elemento.showModal();
      } else if (!this.abierto() && elemento.open) {
        elemento.close();
      }
    });
  }

  protected alCerrar(): void {
    if (!this.confirmado) {
      this.cancelar.emit();
    }
  }

  protected aceptar(): void {
    this.confirmado = true;
    this.confirmar.emit();
    this.dialogo().nativeElement.close();
  }
}
