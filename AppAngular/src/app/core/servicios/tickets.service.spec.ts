import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { entorno } from '../../../entornos/entorno';
import { ErrorApi } from '../errores/error-api';
import { erroresInterceptor } from '../interceptores/errores.interceptor';
import { usuarioInterceptor } from '../interceptores/usuario.interceptor';
import { FILTROS_POR_DEFECTO } from '../modelos/ticket.modelo';
import { SesionUsuarioService } from './sesion-usuario.service';
import { TicketsService } from './tickets.service';

describe('TicketsService', () => {
  let servicio: TicketsService;
  let http: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([usuarioInterceptor, erroresInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    servicio = TestBed.inject(TicketsService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('envía filtros, paginación y orden como parámetros de consulta', () => {
    servicio.buscar({ ...FILTROS_POR_DEFECTO, status: 'Open', priority: 'High', q: '  vpn ', page: 2 }).subscribe();

    const solicitud = http.expectOne((req) => req.url === `${entorno.urlApi}/api/tickets`);
    expect(solicitud.request.params.get('status')).toBe('Open');
    expect(solicitud.request.params.get('priority')).toBe('High');
    expect(solicitud.request.params.get('q')).toBe('vpn');
    expect(solicitud.request.params.get('page')).toBe('2');
    expect(solicitud.request.params.get('pageSize')).toBe('10');
    solicitud.flush({
      items: [],
      page: 2,
      pageSize: 10,
      totalCount: 0,
      totalPages: 0,
      hasPreviousPage: true,
      hasNextPage: false,
    });
  });

  it('no envía filtros vacíos', () => {
    servicio.buscar(FILTROS_POR_DEFECTO).subscribe();

    const solicitud = http.expectOne((req) => req.url === `${entorno.urlApi}/api/tickets`);
    expect(solicitud.request.params.has('status')).toBe(false);
    expect(solicitud.request.params.has('q')).toBe(false);
    solicitud.flush({
      items: [],
      page: 1,
      pageSize: 10,
      totalCount: 0,
      totalPages: 0,
      hasPreviousPage: false,
      hasNextPage: false,
    });
  });

  it('agrega el encabezado X-User con el usuario actual', () => {
    TestBed.inject(SesionUsuarioService).cambiarCorreo('Ana.Perez@Tecnova.com');

    servicio.obtenerPorId('1b4e28ba-2fa1-11d2-883f-0016d3cca427').subscribe();

    const solicitud = http.expectOne(`${entorno.urlApi}/api/tickets/1b4e28ba-2fa1-11d2-883f-0016d3cca427`);
    expect(solicitud.request.headers.get('X-User')).toBe('ana.perez@tecnova.com');
    solicitud.flush({});
  });

  it('cambia el estado con PATCH y el cuerpo esperado por la API', () => {
    servicio.cambiarEstado('abc', 'InProgress').subscribe();

    const solicitud = http.expectOne(`${entorno.urlApi}/api/tickets/abc/status`);
    expect(solicitud.request.method).toBe('PATCH');
    expect(solicitud.request.body).toEqual({ status: 'InProgress' });
    solicitud.flush({});
  });

  it('entrega un ErrorApi en español cuando la API responde 404', () => {
    let recibido: unknown;
    servicio.obtenerPorId('abc').subscribe({ error: (error: unknown) => (recibido = error) });

    http
      .expectOne(`${entorno.urlApi}/api/tickets/abc`)
      .flush({ title: 'No encontrado' }, { status: 404, statusText: 'Not Found' });

    expect(recibido).toBeInstanceOf(ErrorApi);
    expect((recibido as ErrorApi).tipo).toBe('no-encontrado');
  });
});
