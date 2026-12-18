import { FormControl } from '@angular/forms';
import { mensajeDeValidacion } from './mensajes-validacion';
import { longitudSinEspacios } from './validadores';

describe('longitudSinEspacios', () => {
  const validador = longitudSinEspacios(5, 10);

  it('no cuenta los espacios de los extremos', () => {
    expect(validador(new FormControl('   abc   '))).toEqual({ minlength: { requiredLength: 5, actualLength: 3 } });
  });

  it('marca como vacío un texto con solo espacios', () => {
    expect(validador(new FormControl('     '))).toEqual({ soloEspacios: true });
  });

  it('acepta un texto dentro del rango', () => {
    expect(validador(new FormControl('  Hola mundo '))).toBeNull();
  });
});

describe('mensajeDeValidacion', () => {
  it('no muestra mensajes antes de que la persona toque el campo', () => {
    const control = new FormControl('', { validators: longitudSinEspacios(5, 10) });
    control.setErrors({ required: true });
    expect(mensajeDeValidacion(control, 'El título')).toBeNull();
  });

  it('respeta el género del campo', () => {
    const control = new FormControl('');
    control.setErrors({ required: true });
    control.markAsTouched();
    expect(mensajeDeValidacion(control, 'La descripción', 'femenino')).toBe('La descripción es obligatoria.');
  });
});
