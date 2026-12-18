# Mesa de Ayuda · App web en Angular

Aplicación web para operar los **tickets de soporte** de la API `HelpDesk` (carpeta [`API/`](../API/README.md) del repositorio).
Corresponde a la sección **2) Ejercicio Práctico Front-End** del examen técnico.

- **Angular 22** con componentes *standalone*, *signals* y detección de cambios sin Zone.js (*zoneless*).
- **TypeScript** en modo estricto (`strict` y `strictTemplates`).
- **Bootstrap 5.3** (solo CSS, sin jQuery) + **Bootstrap Icons** para la parte visual y responsive.
- **Vitest** para las pruebas unitarias (el *test runner* por defecto de Angular 21+).

## Qué hace

| Pantalla | Funcionalidad |
|---|---|
| **Listado** (`/tickets`) | Tabla en escritorio y tarjetas en móvil con título, prioridad, estado y fecha de creación. Filtros por estado y prioridad, búsqueda por texto (se aplica mientras escribes), orden y paginación **en el servidor**. Los filtros viven en la URL: se pueden compartir y el botón *Atrás* los respeta. |
| **Nuevo ticket** (`/tickets/nuevo`) | Formulario reactivo con validaciones (obligatorio + longitudes, igual que la API), contador de caracteres, resumen de errores accesible y errores del servidor mostrados en su campo. |
| **Detalle** (`/tickets/:id`) | Datos del ticket, línea de estados, comentarios, agregar comentario y botones para cambiar de estado según `allowedStatusTransitions` (Open → InProgress → Resolved → Closed). Cerrar pide confirmación con un diálogo accesible. |
| **Errores** | Esqueletos (*skeleton*) mientras carga, barra de progreso global, mensajes claros para 400/401/404/409/500 y sin conexión, botón *Reintentar* y notificaciones (*toasts*) en lugar de `alert()`. |

## Requisitos

| Herramienta | Versión | Comentario |
|---|---|---|
| Node.js | **22.22.3 o superior** (o 24 LTS) | Angular 22 no funciona con Node 20 o anteriores. Descargar de <https://nodejs.org>. |
| npm | 10 o superior | Viene con Node. |
| API HelpDesk | ejecutándose en `http://localhost:5080` | Ver [`API/README.md`](../API/README.md). |

Opcional: Visual Studio Code con la extensión **Angular Language Service** (el proyecto la recomienda al abrirlo).
Visual Studio 2026 también abre la carpeta (*Archivo → Abrir → Carpeta*), aunque para Angular es más cómodo VS Code.

## Cómo ejecutar

1. Arrancar la API (en otra terminal o desde Visual Studio con F5):

   ```bash
   cd API
   dotnet run --project src/HelpDesk.Api --launch-profile http
   ```

2. Instalar dependencias y arrancar la app:

   ```bash
   cd AppAngular
   npm install
   npm start
   ```

3. Abrir <http://localhost:4200>.

La API ya permite (CORS) el origen `http://localhost:4200` en Development. La URL de la API se configura en `src/entornos/entorno.development.ts` (desarrollo) y `src/entornos/entorno.ts` (producción).

### Otros comandos

| Comando | Para qué |
|---|---|
| `npm test` | Pruebas unitarias con Vitest (`npm test -- --watch=false` para una sola corrida). |
| `npm run build` | Compilación de producción en `dist/mesa-ayuda-web/browser`. |
| `npx prettier --write "src/**/*.{ts,html,scss}"` | Formatear el código. |

## Usuario (encabezado `X-User`)

La API identifica a quien hace la solicitud con el encabezado `X-User` (un correo). La app lo agrega en **todas** las llamadas con un interceptor.
El usuario actual se ve arriba a la derecha (por defecto `carlos@tecnova.com`); con **Cambiar** se puede escribir otro correo, que se guarda en `localStorage`.

## Estructura

```
src/
├── entornos/                    URL de la API y usuario por defecto (desarrollo / producción)
└── app/
    ├── core/                    Una sola instancia para toda la app
    │   ├── modelos/             Tipos que reflejan el JSON de la API (Ticket, Comentario, ResultadoPaginado…)
    │   ├── servicios/           TicketsService (HttpClient), sesión de usuario, notificaciones, indicador de carga
    │   ├── interceptores/       X-User, indicador de carga y traducción centralizada de errores
    │   ├── errores/             ErrorApi y traductor de errores HTTP a mensajes en español
    │   ├── guardas/             idTicketValidoGuard (evita llamar a la API con ids mal formados)
    │   ├── layout/              Encabezado y selector de usuario
    │   └── paginas/             Página 404
    ├── shared/                  Piezas reutilizables sin lógica de negocio
    │   ├── componentes/         Insignias, esqueleto, mensaje de error, estado vacío, paginador, diálogo, toasts
    │   ├── pipes/               Etiquetas en español (estado, prioridad) y fecha relativa
    │   └── utilidades/          Validadores, mensajes de validación, etiquetas de acciones
    └── features/tickets/        Todo lo de tickets (se carga de forma diferida, lazy loading)
        ├── datos/               Stores con signals (lista y detalle) y mapeo filtros ↔ URL
        ├── componentes/         Panel de filtros, tabla/tarjetas, acciones de estado, comentarios
        ├── paginas/             Listado, nuevo ticket y detalle
        └── tickets.routes.ts
```

Más detalle (decisiones, mejoras futuras) en [`docs/frontend-notes.md`](docs/frontend-notes.md). Capturas en [`docs/ui-screenshots/`](docs/ui-screenshots/).

## Convención de nombres

Clases, archivos, carpetas, métodos y textos de la interfaz están en **español**. Se mantienen en inglés solo las cosas que vienen del contrato de la API (propiedades JSON como `title` o `createdAt`, valores como `Open` o `High` y rutas `/api/tickets`) y el nombre `TicketsService`, que es el que pide el enunciado.
