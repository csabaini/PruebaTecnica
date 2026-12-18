import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject, isDevMode } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { traducirErrorHttp } from '../errores/traductor-errores';
import { NotificacionesService } from '../servicios/notificaciones.service';

export const erroresInterceptor: HttpInterceptorFn = (solicitud, siguiente) => {
  const notificaciones = inject(NotificacionesService);

  return siguiente(solicitud).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse)) {
        return throwError(() => error);
      }

      const errorApi = traducirErrorHttp(error);

      if (errorApi.tipo === 'no-autorizado') {
        notificaciones.aviso(errorApi.detalle);
      }

      if (isDevMode() && errorApi.estado >= 500) {
        console.error(`[API] ${solicitud.method} ${solicitud.urlWithParams} respondió ${errorApi.estado}`, errorApi);
      }

      return throwError(() => errorApi);
    }),
  );
};
