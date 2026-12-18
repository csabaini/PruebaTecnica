import { DatePipe } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  effect,
  inject,
  input,
  signal,
  untracked,
  viewChild,
} from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterLink } from '@angular/router';
import { comoErrorApi } from '../../../core/errores/traductor-errores';
import { EstadoTicket } from '../../../core/modelos/ticket.modelo';
import { NotificacionesService } from '../../../core/servicios/notificaciones.service';
import { Esqueleto } from '../../../shared/componentes/esqueleto';
import { EstadoVacio } from '../../../shared/componentes/estado-vacio';
import { InsigniaEstado } from '../../../shared/componentes/insignia-estado';
import { InsigniaPrioridad } from '../../../shared/componentes/insignia-prioridad';
import { MensajeError } from '../../../shared/componentes/mensaje-error';
import { EtiquetaEstadoPipe } from '../../../shared/pipes/etiqueta-estado.pipe';
import { FechaRelativaPipe } from '../../../shared/pipes/fecha-relativa.pipe';
import { AccionesEstado } from '../componentes/acciones-estado';
import { FormularioComentario } from '../componentes/formulario-comentario';
import { LineaEstados } from '../componentes/linea-estados';
import { ListaComentarios } from '../componentes/lista-comentarios';
import { DetalleTicketStore } from '../datos/detalle-ticket.store';

@Component({
  selector: 'app-detalle-ticket',
  imports: [
    RouterLink,
    DatePipe,
    FechaRelativaPipe,
    Esqueleto,
    EstadoVacio,
    MensajeError,
    InsigniaEstado,
    InsigniaPrioridad,
    AccionesEstado,
    LineaEstados,
    ListaComentarios,
    FormularioComentario,
  ],
  providers: [DetalleTicketStore],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './detalle-ticket.html',
})
export class DetalleTicket {
  readonly id = input.required<string>();

  protected readonly store = inject(DetalleTicketStore);
  private readonly notificaciones = inject(NotificacionesService);
  private readonly titulo = inject(Title);
  private readonly etiquetaEstado = new EtiquetaEstadoPipe();

  protected readonly enviandoComentario = signal(false);
  protected readonly errorAccion = signal<string | null>(null);

  private readonly formularioComentario = viewChild(FormularioComentario);
  private readonly encabezado = viewChild<ElementRef<HTMLElement>>('encabezado');
  private idEnfocado: string | null = null;

  constructor() {
    effect(() => {
      const id = this.id();
      untracked(() => this.store.cargar(id));
    });

    effect(() => {
      const ticket = this.store.ticket();
      if (ticket) {
        this.titulo.setTitle(`${ticket.title} · Mesa de Ayuda`);
        if (this.idEnfocado !== ticket.id) {
          this.idEnfocado = ticket.id;
          untracked(() => setTimeout(() => this.encabezado()?.nativeElement.focus()));
        }
      }
    });

    inject(DestroyRef).onDestroy(() => this.store.destruir());
  }

  protected recargar(): void {
    this.store.cargar(this.id());
  }

  protected cambiarEstado(destino: EstadoTicket): void {
    this.errorAccion.set(null);
    this.store.cambiarEstado(destino).subscribe({
      next: (ticket) => {
        this.notificaciones.exito(`El ticket ahora está "${this.etiquetaEstado.transform(ticket.status)}".`);
        setTimeout(() => document.getElementById('tituloEstado')?.focus());
      },
      error: (error: unknown) => {
        const errorApi = comoErrorApi(error);
        this.errorAccion.set(errorApi.detalle);
        this.notificaciones.error(errorApi.detalle);
        if (errorApi.tipo === 'conflicto') {
          this.store.cargarTicket(this.id());
        }
      },
    });
  }

  protected comentar(texto: string): void {
    this.enviandoComentario.set(true);
    this.store.agregarComentario(texto).subscribe({
      next: () => {
        this.enviandoComentario.set(false);
        this.formularioComentario()?.reiniciar();
        this.notificaciones.exito('Comentario agregado.');
      },
      error: (error: unknown) => {
        this.enviandoComentario.set(false);
        const errorApi = comoErrorApi(error);
        const mensajeCampo = errorApi.erroresPorCampo['text']?.[0];
        if (mensajeCampo) {
          this.formularioComentario()?.mostrarErrorDelServidor(mensajeCampo);
          return;
        }
        this.notificaciones.error(errorApi.detalle);
        if (errorApi.tipo === 'conflicto') {
          this.store.cargarTicket(this.id());
        }
      },
    });
  }
}
