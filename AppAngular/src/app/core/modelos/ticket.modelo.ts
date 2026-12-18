export const ESTADOS_TICKET = ['Open', 'InProgress', 'Resolved', 'Closed'] as const;
export const PRIORIDADES_TICKET = ['Low', 'Medium', 'High', 'Critical'] as const;
export const CAMPOS_ORDEN_TICKET = ['CreatedAt', 'UpdatedAt', 'Priority', 'Status', 'Title'] as const;
export const DIRECCIONES_ORDEN = ['Asc', 'Desc'] as const;

export type EstadoTicket = (typeof ESTADOS_TICKET)[number];
export type PrioridadTicket = (typeof PRIORIDADES_TICKET)[number];
export type CampoOrdenTicket = (typeof CAMPOS_ORDEN_TICKET)[number];
export type DireccionOrden = (typeof DIRECCIONES_ORDEN)[number];

export interface Ticket {
  id: string;
  title: string;
  description: string;
  priority: PrioridadTicket;
  status: EstadoTicket;
  createdAt: string;
  updatedAt: string;
  createdBy: string;
  createdByName: string;
  allowedStatusTransitions: EstadoTicket[];
}

export interface Comentario {
  id: string;
  ticketId: string;
  text: string;
  createdAt: string;
  createdBy: string;
  createdByName: string;
}

export interface ResultadoPaginado<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface FiltrosTickets {
  status: EstadoTicket | null;
  priority: PrioridadTicket | null;
  q: string;
  page: number;
  pageSize: number;
  sortBy: CampoOrdenTicket;
  sortDirection: DireccionOrden;
}

export interface CrearTicketSolicitud {
  title: string;
  description: string;
  priority: PrioridadTicket;
}

export interface CrearComentarioSolicitud {
  text: string;
}

export const FILTROS_POR_DEFECTO: FiltrosTickets = {
  status: null,
  priority: null,
  q: '',
  page: 1,
  pageSize: 10,
  sortBy: 'CreatedAt',
  sortDirection: 'Desc',
};

export const REGLAS_TICKET = {
  tituloMinimo: 5,
  tituloMaximo: 120,
  descripcionMinima: 10,
  descripcionMaxima: 2000,
  comentarioMinimo: 2,
  comentarioMaximo: 1000,
  busquedaMaxima: 100,
} as const;
