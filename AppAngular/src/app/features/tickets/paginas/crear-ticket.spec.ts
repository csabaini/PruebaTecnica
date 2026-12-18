import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CrearTicket } from './crear-ticket';

describe('CrearTicket', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [CrearTicket],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
  });

  it('muestra el resumen de errores y no llama a la API si el formulario está vacío', async () => {
    const fixture = TestBed.createComponent(CrearTicket);
    await fixture.whenStable();
    const elemento = fixture.nativeElement as HTMLElement;

    elemento.querySelector<HTMLButtonElement>('button[type=submit]')!.click();
    await fixture.whenStable();

    const resumen = elemento.querySelector('#resumenErrores');
    expect(resumen?.textContent).toContain('El título es obligatorio.');
    expect(resumen?.textContent).toContain('La descripción es obligatoria.');
    expect(resumen?.textContent).toContain('La prioridad es obligatoria.');
    TestBed.inject(HttpTestingController).verify();
  });
});
