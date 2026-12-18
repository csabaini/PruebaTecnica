# Examen técnico · Mesa de Ayuda (tickets de soporte)

Solución completa del examen técnico: API REST en .NET 8, app web en Angular, scripts de base de datos y caso de análisis de arquitectura.

## Estructura del repositorio

```
/API            API REST .NET 8 (Domain, Application, Infrastructure, Api) + tests xUnit + colección Postman
/API/db         Scripts SQL de la Parte 3 en SQL Server y SQLite, con las respuestas
/AppAngular     App web Angular (standalone, signals, Bootstrap 5.3) + tests Vitest + capturas
/Arquitectura   Caso de análisis (Parte 4), ADRs y diagramas
```

| Parte del examen | Dónde está |
|---|---|
| 1) Backend | [API/](API/README.md) · [API/docs/backend-decisions.md](API/docs/backend-decisions.md) |
| 2) Front-end | [AppAngular/](AppAngular/README.md) · [AppAngular/docs/frontend-notes.md](AppAngular/docs/frontend-notes.md) · [AppAngular/docs/ui-screenshots/](AppAngular/docs/ui-screenshots/) |
| 3) Base de datos | [API/db/](API/db/README.md) |
| 4) Caso de análisis | [Arquitectura/caso-analisis-incidencias.md](Arquitectura/caso-analisis-incidencias.md) · [Arquitectura/adr/](Arquitectura/adr/) · [Arquitectura/diagramas/](Arquitectura/diagramas/) |

## Versión de .NET

El enunciado menciona .NET 6 en las instrucciones generales y .NET 8 en el ejercicio de backend. Se usó **.NET 8**, que es la versión que pide el ejercicio; .NET 6 ya no tiene soporte desde noviembre de 2024.

## Requisitos

| Herramienta | Versión |
|---|---|
| .NET SDK | 8.0 o superior |
| Node.js | 22.22.3 o superior (o 24 LTS) |
| npm | 10 o superior |

No se necesita instalar una base de datos: la API usa SQLite y crea el archivo al arrancar.

## Cómo ejecutar

### Backend

```powershell
cd API
dotnet restore
dotnet build
dotnet test
dotnet run --project src/HelpDesk.Api --launch-profile http
```

- API: <http://localhost:5080>
- Swagger: <http://localhost:5080/swagger>
- Health check: <http://localhost:5080/health>

### Frontend

En otra terminal, con la API corriendo:

```powershell
cd AppAngular
npm install
npm test -- --watch=false
npm start
```

Abrir <http://localhost:4200>.

Más detalle en [API/README.md](API/README.md) y [AppAngular/README.md](AppAngular/README.md).

## Endpoints

Todas las rutas `/api/*` requieren el encabezado `X-User` con el correo del usuario.

| Método | Ruta | Descripción | Códigos |
|---|---|---|---|
| GET | `/api/tickets` | Búsqueda con filtros (`status`, `priority`, `q`), paginación (`page`, `pageSize`) y orden (`sortBy`, `sortDirection`) | 200, 400, 401 |
| GET | `/api/tickets/{id}` | Detalle de un ticket | 200, 401, 404 |
| POST | `/api/tickets` | Crear ticket (queda en `Open`) | 201, 400, 401 |
| PUT | `/api/tickets/{id}` | Actualizar título, descripción y prioridad | 200, 400, 401, 404, 409 |
| PATCH | `/api/tickets/{id}/status` | Cambiar estado | 200, 400, 401, 404, 409 |
| POST | `/api/tickets/{id}/comments` | Agregar comentario | 201, 400, 401, 404, 409 |
| GET | `/api/tickets/{id}/comments` | Listar comentarios | 200, 401, 404 |
| GET | `/health` | Estado de la API y la base de datos | 200, 503 |

### Ejemplos de requests

Crear un ticket:

```bash
curl -X POST http://localhost:5080/api/tickets \
  -H "X-User: carlos@tecnova.com" -H "Content-Type: application/json" \
  -d '{"title":"Outlook no sincroniza","description":"El correo no sincroniza desde ayer.","priority":"High"}'
```

Buscar tickets abiertos que contengan "outlook", ordenados por prioridad:

```bash
curl "http://localhost:5080/api/tickets?status=Open&q=outlook&page=1&pageSize=5&sortBy=Priority&sortDirection=Desc" \
  -H "X-User: carlos@tecnova.com"
```

Cambiar el estado y agregar un comentario:

```bash
curl -X PATCH http://localhost:5080/api/tickets/{id}/status \
  -H "X-User: carlos@tecnova.com" -H "Content-Type: application/json" -d '{"status":"InProgress"}'

curl -X POST http://localhost:5080/api/tickets/{id}/comments \
  -H "X-User: carlos@tecnova.com" -H "Content-Type: application/json" -d '{"text":"Revisando el caso."}'
```

La colección `API/postman/HelpDesk.postman_collection.json` incluye el flujo completo con los casos de error.
El formato de errores (RFC 7807), los parámetros de búsqueda y las transiciones de estado están detallados en [API/README.md](API/README.md).

## Pruebas

| Proyecto | Comando | Resultado |
|---|---|---|
| Backend | `dotnet test` en `API/` | 95 tests (72 unitarios + 23 de integración) |
| Frontend | `npm test -- --watch=false` en `AppAngular/` | 19 pruebas con Vitest |

## Autoría y uso de IA

Desarrollé todo este trabajo solicitando la ayuda de Claude (IA de Anthropic). Yo di las directrices y definí la arquitectura: requisitos, capas, tecnologías y criterios de calidad. Claude implementó el código y la documentación siguiendo esas indicaciones, y yo revisé cada parte, tomé las decisiones y validé el funcionamiento y los tests.
