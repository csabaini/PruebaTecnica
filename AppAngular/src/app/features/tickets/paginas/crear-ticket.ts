import { ChangeDetectionStrategy, Component, ElementRef, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ErrorApi } from '../../../core/errores/error-api';
import { comoErrorApi } from '../../../core/errores/traductor-errores';
import { PRIORIDADES_TICKET, PrioridadTicket, REGLAS_TICKET } from '../../../core/modelos/ticket.modelo';
import { NotificacionesService } from '../../../core/servicios/notificaciones.service';
import { TicketsService } from '../../../core/servicios/tickets.service';
import { MensajeError } from '../../../shared/componentes/mensaje-error';
import { EtiquetaPrioridadPipe } from '../../../shared/pipes/etiqueta-prioridad.pipe';
import { aplicarErroresDelServidor } from '../../../shared/utilidades/errores-formulario';
import { mensajeDeValidacion } from '../../../shared/utilidades/mensajes-validacion';
import { longitudSinEspacios } from '../../../shared/utilidades/validadores';

const NOMBRES_CAMPOS = {
  title: { nombre: 'El título', genero: 'masculino' },
  description: { nombre: 'La descripción', genero: 'femenino' },
  priority: { nombre: 'La prioridad', genero: 'femenino' },
} as const;

const DESCRIPCIONES_PRIORIDAD: Record<PrioridadTicket, string> = {
  Low: 'Puede esperar, no bloquea el trabajo.',
  Medium: 'Afecta el trabajo pero hay alternativa.',
  High: 'Bloquea a una persona o a un proceso.',
  Critical: 'Afecta a muchas personas o a un servicio crítico.',
};

type CampoFormulario = keyof typeof NOMBRES_CAMPOS;

@Component({
  selector: 'app-crear-ticket',
  imports: [ReactiveFormsModule, RouterLink, MensajeError, EtiquetaPrioridadPipe],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './crear-ticket.html',
})
export class CrearTicket {
  private readonly ticketsService = inject(TicketsService);
  private readonly notificaciones = inject(NotificacionesService);
  private readonly router = inject(Router);
  private readonly elemento = inject<ElementRef<HTMLElement>>(ElementRef);

  protected readonly reglas = REGLAS_TICKET;
  protected readonly prioridades = PRIORIDADES_TICKET;
  protected readonly descripcionesPrioridad = DESCRIPCIONES_PRIORIDAD;
  protected readonly guardando = signal(false);
  protected readonly errorGeneral = signal<ErrorApi | null>(null);
  protected readonly intentoEnviar = signal(false);

  protected readonly formulario = inject(FormBuilder).nonNullable.group({
    title: ['', [Validators.required, longitudSinEspacios(REGLAS_TICKET.tituloMinimo, REGLAS_TICKET.tituloMaximo)]],
    description: [
      '',
      [Validators.required, longitudSinEspacios(REGLAS_TICKET.descripcionMinima, REGLAS_TICKET.descripcionMaxima)],
    ],
    priority: ['' as PrioridadTicket | '', [Validators.required]],
  });

  protected error(campo: CampoFormulario): string | null {
    const { nombre, genero } = NOMBRES_CAMPOS[campo];
    return mensajeDeValidacion(this.formulario.controls[campo], nombre, genero);
  }

  protected erroresResumen(): { campo: CampoFormulario; mensaje: string }[] {
    return (Object.keys(NOMBRES_CAMPOS) as CampoFormulario[])
      .map((campo) => ({ campo, mensaje: this.error(campo) }))
      .filter((item): item is { campo: CampoFormulario; mensaje: string } => item.mensaje !== null);
  }

  protected enfocar(campo: CampoFormulario): void {
    this.elemento.nativeElement.querySelector<HTMLElement>(`[formControlName="${campo}"]`)?.focus();
  }

  protected guardar(): void {
    this.intentoEnviar.set(true);
    this.errorGeneral.set(null);

    if (this.formulario.invalid) {
      this.formulario.markAllAsTouched();
      queueMicrotask(() => this.elemento.nativeElement.querySelector<HTMLElement>('#resumenErrores')?.focus());
      return;
    }

    const valores = this.formulario.getRawValue();
    this.guardando.set(true);

    this.ticketsService
      .crear({
        title: valores.title.trim(),
        description: valores.description.trim(),
        priority: valores.priority as PrioridadTicket,
      })
      .subscribe({
        next: (ticket) => {
          this.notificaciones.exito(`Ticket "${ticket.title}" creado correctamente.`);
          void this.router.navigate(['/tickets', ticket.id]);
        },
        error: (error: unknown) => {
          this.guardando.set(false);
          const errorApi = comoErrorApi(error);
          const quedaronSinAsignar = aplicarErroresDelServidor(this.formulario, errorApi);
          if (!errorApi.tieneErroresDeCampo || quedaronSinAsignar) {
            this.errorGeneral.set(errorApi);
          }
          queueMicrotask(() =>
            this.elemento.nativeElement.querySelector<HTMLElement>('#resumenErrores, .alert')?.focus(),
          );
        },
      });
  }
}
