import { AbstractControl } from '@angular/forms';

export type Genero = 'masculino' | 'femenino';

export function mensajeDeValidacion(
  control: AbstractControl | null,
  nombreCampo: string,
  genero: Genero = 'masculino',
): string | null {
  if (!control || !control.errors || !(control.touched || control.dirty)) {
    return null;
  }

  const errores = control.errors;

  if (errores['required'] || errores['soloEspacios']) {
    return `${nombreCampo} es ${genero === 'femenino' ? 'obligatoria' : 'obligatorio'}.`;
  }
  if (errores['minlength']) {
    const { requiredLength, actualLength } = errores['minlength'];
    return `${nombreCampo} debe tener al menos ${requiredLength} caracteres (llevas ${actualLength}).`;
  }
  if (errores['maxlength']) {
    return `${nombreCampo} no puede superar los ${errores['maxlength'].requiredLength} caracteres.`;
  }
  if (errores['servidor']) {
    return errores['servidor'];
  }
  return `${nombreCampo} no es ${genero === 'femenino' ? 'válida' : 'válido'}.`;
}
