export type TipoErrorApi =
  'sin-conexion' | 'validacion' | 'no-autorizado' | 'no-encontrado' | 'conflicto' | 'servidor' | 'desconocido';

export class ErrorApi extends Error {
  constructor(
    readonly tipo: TipoErrorApi,
    readonly estado: number,
    readonly titulo: string,
    readonly detalle: string,
    readonly erroresPorCampo: Record<string, string[]> = {},
    readonly codigoSeguimiento: string | null = null,
  ) {
    super(detalle);
    this.name = 'ErrorApi';
  }

  get tieneErroresDeCampo(): boolean {
    return Object.keys(this.erroresPorCampo).length > 0;
  }
}
