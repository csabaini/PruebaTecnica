import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { finalize } from 'rxjs';
import { IndicadorCargaService } from '../servicios/indicador-carga.service';

export const cargaInterceptor: HttpInterceptorFn = (solicitud, siguiente) => {
  const indicador = inject(IndicadorCargaService);
  indicador.iniciar();
  return siguiente(solicitud).pipe(finalize(() => indicador.terminar()));
};
