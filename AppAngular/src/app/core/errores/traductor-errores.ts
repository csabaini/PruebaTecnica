import { HttpErrorResponse } from '@angular/common/http';
import { ErrorApi } from './error-api';

interface DetalleProblema {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
  traceId?: string;
}

const MENSAJES = {
  sinConexion: 'No se pudo conectar con el servidor. Revisa que la API esté en ejecución e inténtalo de nuevo.',
  validacion: 'Hay datos que no son válidos. Revisa los campos marcados.',
  noAutorizado: 'Tu usuario no es válido. Escribe un correo electrónico válido en la parte superior.',
  noEncontrado: 'No encontramos lo que buscas. Es posible que se haya eliminado o que el enlace sea incorrecto.',
  conflicto: 'La operación no se pudo completar por el estado actual del ticket.',
  servidor: 'Ocurrió un error inesperado en el servidor. Inténtalo de nuevo en unos minutos.',
  desconocido: 'Ocurrió un error inesperado. Inténtalo de nuevo.',
} as const;

function leerProblema(cuerpo: unknown): DetalleProblema {
  if (cuerpo && typeof cuerpo === 'object') {
    return cuerpo as DetalleProblema;
  }
  if (typeof cuerpo === 'string') {
    try {
      return JSON.parse(cuerpo) as DetalleProblema;
    } catch {
      return {};
    }
  }
  return {};
}

export function traducirErrorHttp(error: HttpErrorResponse): ErrorApi {
  const problema = leerProblema(error.error);
  const codigo = problema.traceId ?? null;

  switch (true) {
    case error.status === 0:
      return new ErrorApi('sin-conexion', 0, 'Sin conexión', MENSAJES.sinConexion);
    case error.status === 400:
      return new ErrorApi(
        'validacion',
        400,
        'Datos no válidos',
        problema.errors ? MENSAJES.validacion : (problema.detail ?? MENSAJES.validacion),
        problema.errors ?? {},
        codigo,
      );
    case error.status === 401:
      return new ErrorApi('no-autorizado', 401, 'Usuario no válido', MENSAJES.noAutorizado, {}, codigo);
    case error.status === 404:
      return new ErrorApi('no-encontrado', 404, 'No encontrado', MENSAJES.noEncontrado, {}, codigo);
    case error.status === 409:
      return new ErrorApi(
        'conflicto',
        409,
        'Operación no permitida',
        problema.detail ?? MENSAJES.conflicto,
        {},
        codigo,
      );
    case error.status >= 500:
      return new ErrorApi('servidor', error.status, 'Error del servidor', MENSAJES.servidor, {}, codigo);
    default:
      return new ErrorApi(
        'desconocido',
        error.status,
        'Error inesperado',
        problema.detail ?? MENSAJES.desconocido,
        {},
        codigo,
      );
  }
}

export function comoErrorApi(error: unknown): ErrorApi {
  if (error instanceof ErrorApi) {
    return error;
  }
  if (error instanceof HttpErrorResponse) {
    return traducirErrorHttp(error);
  }
  return new ErrorApi('desconocido', -1, 'Error inesperado', MENSAJES.desconocido);
}
