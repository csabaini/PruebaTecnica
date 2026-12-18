import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function longitudSinEspacios(minimo: number, maximo: number): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const valor = typeof control.value === 'string' ? control.value.trim().replace(/[ \t]+/g, ' ') : '';
    if (!valor) {
      return control.value ? { soloEspacios: true } : null;
    }
    if (valor.length < minimo) {
      return { minlength: { requiredLength: minimo, actualLength: valor.length } };
    }
    if (valor.length > maximo) {
      return { maxlength: { requiredLength: maximo, actualLength: valor.length } };
    }
    return null;
  };
}
