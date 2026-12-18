import { convertToParamMap } from '@angular/router';
import { FILTROS_POR_DEFECTO } from '../../../core/modelos/ticket.modelo';
import { filtrosAUrl, filtrosDesdeUrl } from './filtros-url';

describe('filtros en la URL', () => {
  it('usa los valores por defecto cuando la URL no trae filtros', () => {
    expect(filtrosDesdeUrl(convertToParamMap({}))).toEqual(FILTROS_POR_DEFECTO);
  });

  it('ignora valores que no existen en la API', () => {
    const filtros = filtrosDesdeUrl(
      convertToParamMap({ estado: 'Borrado', prioridad: 'Urgente', pagina: '-3', tamano: '999' }),
    );
    expect(filtros.status).toBeNull();
    expect(filtros.priority).toBeNull();
    expect(filtros.page).toBe(1);
    expect(filtros.pageSize).toBe(10);
  });

  it('ida y vuelta: lo que se escribe en la URL se vuelve a leer igual', () => {
    const original = { ...FILTROS_POR_DEFECTO, status: 'Resolved' as const, q: 'correo', page: 3, pageSize: 20 };
    const parametros = Object.fromEntries(Object.entries(filtrosAUrl(original)).filter(([, valor]) => valor !== null));
    expect(filtrosDesdeUrl(convertToParamMap(parametros))).toEqual(original);
  });
});
