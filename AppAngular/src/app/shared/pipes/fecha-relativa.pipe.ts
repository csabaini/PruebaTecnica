import { Pipe, PipeTransform } from '@angular/core';

const formateador = new Intl.RelativeTimeFormat('es', { numeric: 'auto' });

const UNIDADES: [Intl.RelativeTimeFormatUnit, number][] = [
  ['year', 31_536_000],
  ['month', 2_592_000],
  ['week', 604_800],
  ['day', 86_400],
  ['hour', 3_600],
  ['minute', 60],
];

@Pipe({ name: 'fechaRelativa' })
export class FechaRelativaPipe implements PipeTransform {
  transform(valor: string | null | undefined, ahora: Date = new Date()): string {
    if (!valor) {
      return '';
    }
    const segundos = Math.round((new Date(valor).getTime() - ahora.getTime()) / 1000);
    for (const [unidad, tamano] of UNIDADES) {
      if (Math.abs(segundos) >= tamano) {
        return formateador.format(Math.round(segundos / tamano), unidad);
      }
    }
    return 'hace un momento';
  }
}
