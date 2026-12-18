import { HttpErrorResponse } from '@angular/common/http';
import { traducirErrorHttp } from './traductor-errores';

function errorHttp(status: number, cuerpo: unknown = null): HttpErrorResponse {
  return new HttpErrorResponse({ status, error: cuerpo, url: 'http://localhost:5080/api/tickets' });
}

describe('traducirErrorHttp', () => {
  it('convierte un error de red en un mensaje de sin conexión', () => {
    const error = traducirErrorHttp(errorHttp(0));
    expect(error.tipo).toBe('sin-conexion');
    expect(error.detalle).toContain('No se pudo conectar');
  });

  it('conserva los errores por campo de un 400', () => {
    const error = traducirErrorHttp(
      errorHttp(400, { title: 'Validación', status: 400, errors: { title: ['El campo es obligatorio.'] } }),
    );
    expect(error.tipo).toBe('validacion');
    expect(error.erroresPorCampo['title']).toEqual(['El campo es obligatorio.']);
    expect(error.tieneErroresDeCampo).toBe(true);
  });

  it('muestra un mensaje amigable para un 404', () => {
    const error = traducirErrorHttp(errorHttp(404, { title: 'No encontrado', status: 404 }));
    expect(error.tipo).toBe('no-encontrado');
    expect(error.detalle).toContain('No encontramos');
  });

  it('usa el detalle de la API para un 409', () => {
    const error = traducirErrorHttp(errorHttp(409, { detail: 'No se puede pasar de Open a Resolved.' }));
    expect(error.tipo).toBe('conflicto');
    expect(error.detalle).toBe('No se puede pasar de Open a Resolved.');
  });

  it('oculta los detalles internos de un 500 y conserva el código de seguimiento', () => {
    const error = traducirErrorHttp(errorHttp(500, { detail: 'NullReferenceException en línea 42', traceId: 'abc:1' }));
    expect(error.tipo).toBe('servidor');
    expect(error.detalle).not.toContain('NullReference');
    expect(error.codigoSeguimiento).toBe('abc:1');
  });
});
