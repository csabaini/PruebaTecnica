import { CanMatchFn, Router } from '@angular/router';
import { inject } from '@angular/core';

const PATRON_GUID = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;

export const idTicketValidoGuard: CanMatchFn = (_ruta, segmentos) => {
  const id = segmentos.at(-1)?.path ?? '';
  return PATRON_GUID.test(id) ? true : inject(Router).createUrlTree(['/no-encontrado']);
};
