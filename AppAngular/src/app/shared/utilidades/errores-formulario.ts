import { FormGroup } from '@angular/forms';
import { ErrorApi } from '../../core/errores/error-api';

export function aplicarErroresDelServidor(formulario: FormGroup, error: ErrorApi): boolean {
  let quedaronSinAsignar = false;

  for (const [campo, mensajes] of Object.entries(error.erroresPorCampo)) {
    const control = formulario.get(campo);
    if (control && mensajes.length > 0) {
      control.setErrors({ servidor: mensajes[0] });
      control.markAsTouched();
    } else {
      quedaronSinAsignar = true;
    }
  }

  return quedaronSinAsignar;
}
