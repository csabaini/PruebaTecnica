import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { entorno } from '../../../entornos/entorno';
import { SesionUsuarioService } from '../servicios/sesion-usuario.service';

export const ENCABEZADO_USUARIO = 'X-User';

export const usuarioInterceptor: HttpInterceptorFn = (solicitud, siguiente) => {
  if (!solicitud.url.startsWith(entorno.urlApi)) {
    return siguiente(solicitud);
  }

  const correo = inject(SesionUsuarioService).correo();
  return siguiente(solicitud.clone({ setHeaders: { [ENCABEZADO_USUARIO]: correo } }));
};
