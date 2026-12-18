import { Params } from '@angular/router';
import {
  CAMPOS_ORDEN_TICKET,
  DIRECCIONES_ORDEN,
  ESTADOS_TICKET,
  FILTROS_POR_DEFECTO,
  FiltrosTickets,
  PRIORIDADES_TICKET,
  REGLAS_TICKET,
} from '../../../core/modelos/ticket.modelo';

const TAMANOS_PERMITIDOS = [5, 10, 20, 50];

function valorPermitido<T extends string>(valor: string | null, permitidos: readonly T[]): T | null {
  return valor && (permitidos as readonly string[]).includes(valor) ? (valor as T) : null;
}

function enteroPositivo(valor: string | null): number | null {
  const numero = Number(valor);
  return Number.isInteger(numero) && numero > 0 ? numero : null;
}

export function filtrosDesdeUrl(parametros: { get(nombre: string): string | null }): FiltrosTickets {
  const tamano = enteroPositivo(parametros.get('tamano'));

  return {
    status: valorPermitido(parametros.get('estado'), ESTADOS_TICKET),
    priority: valorPermitido(parametros.get('prioridad'), PRIORIDADES_TICKET),
    q: (parametros.get('buscar') ?? '').slice(0, REGLAS_TICKET.busquedaMaxima),
    page: enteroPositivo(parametros.get('pagina')) ?? FILTROS_POR_DEFECTO.page,
    pageSize: tamano && TAMANOS_PERMITIDOS.includes(tamano) ? tamano : FILTROS_POR_DEFECTO.pageSize,
    sortBy: valorPermitido(parametros.get('orden'), CAMPOS_ORDEN_TICKET) ?? FILTROS_POR_DEFECTO.sortBy,
    sortDirection: valorPermitido(parametros.get('direccion'), DIRECCIONES_ORDEN) ?? FILTROS_POR_DEFECTO.sortDirection,
  };
}

export function filtrosAUrl(filtros: FiltrosTickets): Params {
  const valorOmitible = <T>(valor: T, porDefecto: T) => (valor === porDefecto ? null : valor);

  return {
    estado: filtros.status,
    prioridad: filtros.priority,
    buscar: filtros.q.trim() || null,
    pagina: valorOmitible(filtros.page, FILTROS_POR_DEFECTO.page),
    tamano: valorOmitible(filtros.pageSize, FILTROS_POR_DEFECTO.pageSize),
    orden: valorOmitible(filtros.sortBy, FILTROS_POR_DEFECTO.sortBy),
    direccion: valorOmitible(filtros.sortDirection, FILTROS_POR_DEFECTO.sortDirection),
  };
}

export function sonFiltrosIguales(a: FiltrosTickets, b: FiltrosTickets): boolean {
  return (Object.keys(a) as (keyof FiltrosTickets)[]).every((clave) => a[clave] === b[clave]);
}
