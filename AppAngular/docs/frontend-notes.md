# Notas del front-end

## Cómo corre

1. Requisitos: **Node.js 22.22.3+ o 24 LTS** y la API `HelpDesk` corriendo en `http://localhost:5080` (`dotnet run --project src/HelpDesk.Api --launch-profile http` dentro de `API/`).
2. `npm install` dentro de `AppAngular/`
3. `npm start` y abrir <http://localhost:4200>.
4. Pruebas: `npm test -- --watch=false` (19 pruebas con Vitest). Build de producción: `npm run build`.

La URL de la API está en `src/entornos/`. El usuario que viaja en `X-User` se cambia desde el encabezado de la app.

## Estructura de carpetas

```
src/app/
├── core/            servicios singleton, interceptores, guardas, modelos, manejo de errores, layout
├── shared/          componentes de presentación reutilizables, pipes y utilidades
└── features/tickets páginas, componentes y estado de la funcionalidad de tickets (lazy loading)
```

| Pieza | Archivo | Rol |
|---|---|---|
| `TicketsService` | `core/servicios/tickets.service.ts` | Única puerta de entrada a la API con `HttpClient`. |
| `usuarioInterceptor` | `core/interceptores/usuario.interceptor.ts` | Agrega `X-User` (trazabilidad) solo a llamadas hacia la API. |
| `erroresInterceptor` | `core/interceptores/errores.interceptor.ts` | Convierte cualquier `HttpErrorResponse` en un `ErrorApi` con mensaje en español; avisa globalmente el 401. |
| `cargaInterceptor` | `core/interceptores/carga.interceptor.ts` | Cuenta las peticiones en curso para la barra de progreso superior. |
| `idTicketValidoGuard` | `core/guardas/id-ticket-valido.guard.ts` | Si el id de la URL no es un GUID manda a la página 404 sin llamar a la API. |
| `ListaTicketsStore` | `features/tickets/datos/lista-tickets.store.ts` | Estado del listado con signals; `switchMap` cancela búsquedas viejas. |
| `DetalleTicketStore` | `features/tickets/datos/detalle-ticket.store.ts` | Estado del detalle: ticket, comentarios, cambio de estado en curso. |

## Decisiones principales

- **Angular 22 standalone + signals, sin NgModules ni Zone.js.** Es la forma recomendada hoy por el equipo de Angular; menos código y detección de cambios más predecible.
- **Estado con signals en *stores* por pantalla** (servicios `@Injectable()` provistos en el componente). Para dos pantallas no se justifica NgRx; los stores dejan la lógica fuera del template y se destruyen al salir de la página.
- **La URL es la fuente de verdad de los filtros.** Recargar la página, compartir el enlace o usar *Atrás* mantienen la búsqueda.
- **Paginación, filtros y orden en el servidor.** La API ya los soporta; así la app escala aunque haya miles de tickets.
- **Búsqueda con `debounceTime(350)` + `distinctUntilChanged` + `switchMap`.** No se dispara una petición por tecla y una respuesta vieja nunca pisa a una nueva.
- **Errores centralizados.** El interceptor traduce el `ProblemDetails` de la API; cada pantalla decide cómo mostrarlo (en línea, en el campo o en un *toast*). Nunca `alert()`.
- **Sin pantallas en blanco.** Esqueleto en la primera carga, resultados atenuados mientras se actualiza, barra de progreso global, estados vacíos con acción sugerida y botón *Reintentar*.
- **Accesibilidad básica.** `lang="es"`, enlace *Saltar al contenido*, `label` en todos los campos, `aria-describedby` para ayudas y errores, foco visible de alto contraste, resumen de errores que recibe el foco, `aria-live` para resultados y notificaciones, diálogo nativo `<dialog>` (atrapa el foco y se cierra con Esc), insignias con texto además de color y respeto de `prefers-reduced-motion`.
- **Responsive con Bootstrap 5.3** (solo los módulos SCSS que se usan): tabla en pantallas medianas y tarjetas en móvil.
- **Validaciones iguales a las de la API** (`REGLAS_TICKET`): título 5–120, descripción 10–2000, comentario 2–1000, ignorando espacios al inicio y al final. Si aun así la API responde 400, el mensaje se coloca en el campo correspondiente.

## Mejoras futuras

1. **Caché y revalidación de consultas** (por ejemplo con `httpResource` o TanStack Query para Angular): mostrar al instante el listado ya visitado y refrescarlo en segundo plano.
2. **Actualizaciones optimistas** al cambiar estado o comentar, con reversión si la API falla, para que la interfaz responda sin esperar al servidor.
3. **Autenticación real** con OpenID Connect/JWT (MSAL o `angular-auth-oidc-client`) en lugar del correo en `X-User`, más roles para ocultar acciones no permitidas.
4. Edición del ticket (la API ya expone `PUT /api/tickets/{id}`), actualizaciones en tiempo real con SignalR, pruebas end-to-end con Playwright y modo oscuro.
