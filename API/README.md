# API de Tickets de Soporte (HelpDesk)

API REST en **.NET 8** para administrar tickets de soporte (helpdesk) y sus comentarios.
Corresponde a la sección **1) Ejercicio Práctico Backend** del examen técnico.

> El enunciado menciona .NET 6 en las instrucciones generales y .NET 8 en el ejercicio. Se usó **.NET 8** porque es la versión que pide explícitamente el ejercicio y es más moderna que .NET 6 (que dejó de tener soporte en noviembre de 2024). Nota: .NET 8 también terminó su soporte oficial el 10 de noviembre de 2026; el código no usa nada exclusivo de la versión 8, así que migrar a .NET 10 (LTS actual) es cambiar `net8.0` por `net10.0` en `Directory.Build.props` y subir las versiones de los paquetes en `Directory.Packages.props`.

## Requisitos

| Herramienta | Versión | Comentario |
|---|---|---|
| .NET SDK | 8.0 o superior | Visual Studio 2026 trae el SDK 10, que compila proyectos `net8.0` sin problema. |
| ASP.NET Core Runtime | 8.0 o superior | Para **ejecutar** la API. Los proyectos tienen `RollForward=Major`: si no está el runtime 8, corren sobre el 10 que trae Visual Studio 2026. |
| Visual Studio 2026 | Workload "ASP.NET y desarrollo web" | Opcional, también funciona con `dotnet` CLI o VS Code. |
| Base de datos | Ninguna | Se usa **SQLite** (archivo `helpdesk.db`), se crea solo al arrancar. |

## Estructura

```
HelpDesk.sln
├── src
│   ├── HelpDesk.Domain           Entidades, enums, reglas de negocio y excepciones de dominio
│   ├── HelpDesk.Application      Casos de uso (services), DTOs con DataAnnotations, interfaces de repositorio
│   ├── HelpDesk.Infrastructure   EF Core: DbContext, configuraciones, migraciones, repositorios
│   └── HelpDesk.Api              Controllers, middleware de errores, autenticación X-User, Swagger, Serilog
├── tests
│   ├── HelpDesk.UnitTests        xUnit: reglas de dominio, validación de DTOs y services (con NSubstitute)
│   └── HelpDesk.IntegrationTests xUnit + WebApplicationFactory: endpoints HTTP reales con SQLite en memoria
└── postman/HelpDesk.postman_collection.json
```

Dependencias entre capas: `Api → Application → Domain` y `Api → Infrastructure → Application`. El dominio no depende de nada.

## Cómo ejecutar

### Visual Studio 2026

1. Abrir `HelpDesk.sln`.
2. Clic derecho en `HelpDesk.Api` → **Establecer como proyecto de inicio**.
3. Elegir el perfil `http` o `https` y presionar **F5**.
4. Se abre Swagger en `http://localhost:5080/swagger`. Presionar **Authorize**, escribir un usuario (ej. `carlos@tecnova.com`) y probar.

### Línea de comandos

```bash
dotnet restore
dotnet build
dotnet run --project src/HelpDesk.Api --launch-profile http
```

Swagger: <http://localhost:5080/swagger> · Health check: <http://localhost:5080/health>

En el entorno `Development` la API aplica las migraciones automáticamente y carga 4 usuarios, 12 tickets y 2 comentarios de ejemplo.

> Si ya habías ejecutado una versión anterior, borra `src/HelpDesk.Api/helpdesk.db` (y los archivos `-shm`/`-wal`) antes de arrancar: la migración `CreacionInicial` se regeneró al agregar la tabla de usuarios.

### Tests

```bash
dotnet test
```

95 tests (72 unitarios + 23 de integración). En Visual Studio: **Prueba → Explorador de pruebas → Ejecutar todas**.

### Migraciones (EF Core)

La migración `CreacionInicial` ya está incluida en `src/HelpDesk.Infrastructure/Persistencia/Migraciones`. Para crear nuevas:

```bash
dotnet tool restore
dotnet ef migrations add NombreDeLaMigracion --project src/HelpDesk.Infrastructure --startup-project src/HelpDesk.Api --output-dir Persistencia/Migraciones
dotnet ef database update --project src/HelpDesk.Infrastructure --startup-project src/HelpDesk.Api
```

En Visual Studio también se puede usar la **Consola del Administrador de paquetes** (`Add-Migration`, `Update-Database`) eligiendo `HelpDesk.Infrastructure` como proyecto predeterminado.

## Autenticación (stub)

Todas las rutas `/api/*` requieren el header **`X-User`** con el **correo electrónico** del usuario (máximo 150 caracteres).
Sin header o con un valor que no es un correo la API responde `401`. El autor (`CreatedBy`) siempre se toma de este header, nunca del body.

La primera vez que llega un correo desconocido, la API lo registra en la tabla `Users` (*just-in-time provisioning*) con un `DisplayName` derivado del correo (`luis.gomez@tecnova.com` → `Luis Gomez`). Tickets y comentarios guardan la FK `CreatedById` hacia ese usuario.
Está implementado como un `AuthenticationHandler` de ASP.NET Core, por lo que pasar a JWT solo requiere cambiar el esquema de autenticación.

## Endpoints

| Método | Ruta | Descripción | Códigos |
|---|---|---|---|
| GET | `/api/tickets` | Búsqueda con filtros, texto, paginación y orden | 200, 400, 401 |
| GET | `/api/tickets/{id}` | Detalle de un ticket | 200, 401, 404 |
| POST | `/api/tickets` | Crear ticket (queda en `Open`) | 201, 400, 401 |
| PUT | `/api/tickets/{id}` | Actualizar título, descripción y prioridad | 200, 400, 401, 404, 409 |
| PATCH | `/api/tickets/{id}/status` | Cambiar estado | 200, 400, 401, 404, 409 |
| POST | `/api/tickets/{id}/comments` | Agregar comentario | 201, 400, 401, 404, 409 |
| GET | `/api/tickets/{id}/comments` | Listar comentarios (antiguo → reciente) | 200, 401, 404 |
| GET | `/health` | Estado de la API y la base de datos (anónimo) | 200, 503 |

### Parámetros de búsqueda

| Parámetro | Valores | Por defecto |
|---|---|---|
| `status` | `Open`, `InProgress`, `Resolved`, `Closed` | todos |
| `priority` | `Low`, `Medium`, `High`, `Critical` | todas |
| `q` | texto (máx. 100) buscado en `title` y `description`, sin distinguir mayúsculas | — |
| `page` | ≥ 1 | 1 |
| `pageSize` | 1 a 100 | 10 |
| `sortBy` | `CreatedAt`, `UpdatedAt`, `Priority`, `Status`, `Title` | `CreatedAt` |
| `sortDirection` | `Asc`, `Desc` | `Desc` |

### Transiciones de estado

| Desde | Puede pasar a |
|---|---|
| Open | InProgress, Closed |
| InProgress | Open, Resolved |
| Resolved | InProgress, Closed |
| Closed | (ninguno, estado final) |

Cualquier otra transición devuelve `409`. Un ticket `Closed` tampoco acepta ediciones (`PUT`) ni comentarios (`409`).
Cada respuesta de ticket incluye `allowedStatusTransitions` para que el frontend sepa qué botones mostrar.

### Ejemplos

```bash
curl -X POST http://localhost:5080/api/tickets \
  -H "X-User: carlos@tecnova.com" -H "Content-Type: application/json" \
  -d '{"title":"Outlook no sincroniza","description":"El correo no sincroniza desde ayer.","priority":"High"}'
```

```json
{
  "id": "caaa23a6-a584-4e9a-aadb-1f48587f31b1",
  "title": "Outlook no sincroniza",
  "description": "El correo no sincroniza desde ayer.",
  "priority": "High",
  "status": "Open",
  "createdAt": "2026-12-15T14:56:56.0612697Z",
  "updatedAt": "2026-12-15T14:56:56.0612697Z",
  "createdBy": "carlos@tecnova.com",
  "createdByName": "Carlos",
  "allowedStatusTransitions": ["InProgress", "Closed"]
}
```

```bash
curl "http://localhost:5080/api/tickets?status=Open&q=outlook&page=1&pageSize=5&sortBy=Priority&sortDirection=Desc" -H "X-User: carlos@tecnova.com"
curl -X PATCH http://localhost:5080/api/tickets/{id}/status -H "X-User: carlos@tecnova.com" -H "Content-Type: application/json" -d '{"status":"InProgress"}'
curl -X POST http://localhost:5080/api/tickets/{id}/comments -H "X-User: carlos@tecnova.com" -H "Content-Type: application/json" -d '{"text":"Revisando el caso."}'
```

### Formato de errores (RFC 7807)

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Se produjeron uno o más errores de validación.",
  "status": 400,
  "instance": "POST /api/tickets",
  "errors": {
    "title": ["El campo 'title' debe tener entre 5 y 120 caracteres. Se ingresaron 3."],
    "priority": ["El campo 'priority' es obligatorio."]
  },
  "traceId": "0HNQQNEKL66KN:00000001"
}
```

| Código | Cuándo |
|---|---|
| 400 | Validación de campos, JSON inválido, campos no permitidos (overposting), enums inválidos |
| 401 | Falta el header `X-User` o tiene un formato inválido |
| 404 | El ticket no existe |
| 409 | Transición de estado inválida o ticket cerrado |
| 500 | Error inesperado (sin detalles internos; el `traceId` permite buscarlo en los logs) |

## Base de datos

Modelo: `Users (Id, Email, DisplayName, CreatedAt)`, `Tickets (…, CreatedById → Users)` y `Comments (…, TicketId → Tickets, CreatedById → Users)`.
`createdBy` en el JSON es el correo del autor y `createdByName` su nombre visible.

Los scripts SQL de la **Parte 3** del examen (DDL, consultas con JOIN/GROUP BY/OFFSET-FETCH, índices, validación de performance y antipatrones), en versión **SQL Server** y **SQLite**, están en [`db/`](../db/README.md), en la raíz del repositorio.

## Logging

Serilog con logs estructurados: consola en todos los entornos y archivo JSON (`src/HelpDesk.Api/logs/helpdesk-AAAAMMDD.json`) en Development.
Se registra cada request (método, ruta, código, duración, usuario), las operaciones críticas (creación, actualización, cambio de estado, comentarios) y los errores.

## Postman

Importar `postman/HelpDesk.postman_collection.json`. Variables: `baseUrl` (`http://localhost:5080`), `user`, `ticketId` (se llena sola al crear un ticket).
Con el **Runner** se ejecuta el flujo completo, incluidos los casos de error, y cada petición tiene tests.

## Decisiones técnicas

Ver [docs/backend-decisions.md](../docs/backend-decisions.md).
