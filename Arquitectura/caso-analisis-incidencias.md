# Caso de análisis: módulo de Gestión de Incidencias (logística)

Parte 4 del examen. Empresa de logística: los operadores registran incidencias cuando falla una entrega, los supervisores cambian estados y asignan responsables, todo cambio queda auditado, hay picos de 10.000 incidencias por día y existe un portal legado en Java del que solo se puede leer.

## A) Requerimientos

### Funcionales

| Id | Requerimiento |
|---|---|
| RF-01 | Un **operador** registra una incidencia asociada a una entrega del sistema legado (número de guía), con tipo (cliente ausente, dirección errónea, paquete dañado, rechazo…), descripción, prioridad y evidencias opcionales (foto). |
| RF-02 | Un **supervisor** cambia el estado siguiendo un flujo definido (Registrada → Asignada → En atención → Resuelta → Cerrada, con Cancelada) y el sistema rechaza transiciones no permitidas. |
| RF-03 | Un **supervisor** asigna o reasigna un responsable (persona o equipo) y la persona asignada recibe una notificación. |
| RF-04 | Toda creación, cambio de estado, asignación y edición queda en un **historial de auditoría** consultable: quién, cuándo, qué cambió (valor anterior y nuevo) y desde dónde. |
| RF-05 | Listado con filtros (estado, tipo, prioridad, centro de distribución, responsable, rango de fechas), búsqueda por guía o texto, paginación y exportación a CSV. |
| RF-06 | Al registrar o ver una incidencia se muestran los datos de la entrega (cliente, ruta, transportista) leídos del portal legado. |
| RF-07 | **API para terceros** (transportistas, clientes B2B) para crear incidencias y consultar su estado, con credenciales propias por integrador. |

### No funcionales

| Id | Requerimiento |
|---|---|
| RNF-01 | **Capacidad**: 10.000 incidencias/día con picos de 5× en la hora punta (~15 por minuto, ráfagas de 5 por segundo); p95 < 300 ms en lecturas y < 500 ms en escrituras. |
| RNF-02 | **Seguridad por defecto**: autenticación OIDC/JWT para usuarios, OAuth2 *client credentials* para terceros, autorización por rol (Operador, Supervisor, Auditor, Integrador), validación de toda entrada, HTTPS obligatorio, *rate limiting* y mínimos privilegios en base de datos. |
| RNF-03 | **Auditoría inmutable**: el historial no se puede editar ni borrar desde la aplicación y se conserva al menos 2 años. |
| RNF-04 | **Disponibilidad** 99,5 % en horario operativo; si el legado no responde, se puede registrar la incidencia igual (degradación controlada). |
| RNF-05 | **Observabilidad**: logs estructurados con id de correlación, métricas de negocio y técnicas, trazas distribuidas y alertas. |
| RNF-06 | **Entrega**: Scrum con releases quincenales, despliegue automatizado (CI/CD) y migraciones de base de datos versionadas. |

### Supuestos

1. La empresa ya tiene un proveedor de identidad corporativo (Entra ID o Keycloak) que puede emitir tokens con roles.
2. El portal legado expone algún medio de lectura: API REST, servicios SOAP o, en el peor caso, una réplica o vista de su base de datos.
3. La base corporativa es SQL Server y el equipo domina .NET y Angular.
4. Una incidencia siempre pertenece a una entrega existente en el legado (se identifica por número de guía).
5. Las evidencias (fotos) se guardan en un almacenamiento de objetos (Blob/S3), no en la base de datos.

### Preguntas abiertas

1. ¿Qué interfaz de lectura ofrece realmente el legado (REST, SOAP, BD) y con qué límites de carga y ventanas de mantenimiento?
2. ¿Qué tan frescos deben estar los datos de la entrega: tiempo real o se acepta una copia de hace unos minutos?
3. ¿Hay acuerdos de nivel de servicio (SLA) por tipo de incidencia que obliguen a escalar automáticamente?
4. ¿Los terceros pueden ver incidencias de otros o solo las propias? ¿Qué campos son confidenciales?
5. ¿Cuánto tiempo hay que conservar la auditoría y si existen requisitos legales (protección de datos personales del destinatario)?
6. ¿Se necesitan notificaciones por correo, SMS o solo dentro de la aplicación?
7. ¿Las incidencias se cierran manualmente o al confirmarse la reentrega en el legado?

## B) Propuesta técnica

![Arquitectura de alto nivel del módulo de incidencias](diagramas/08-incidencias-alto-nivel.png)

### Componentes y capas

- **Front web Angular** (mismo enfoque que la app de tickets): `core/` (autenticación OIDC, interceptores de token y errores, guardas por rol), `shared/` y *features* por dominio (`incidencias/`, `asignaciones/`, `auditoria/`). Las acciones se muestran u ocultan según el rol, pero la API vuelve a validar siempre.
- **API Gateway** (Azure API Management, YARP o Kong): termina TLS, aplica *rate limiting* y cuotas por integrador, valida tokens y publica la documentación OpenAPI para terceros.
- **API .NET** como **monolito modular**: un solo despliegue con módulos separados por carpeta y proyecto (`Incidencias`, `Asignaciones`, `Auditoria`, `IntegracionLegado`). Cada módulo sigue las capas ya usadas en la API de tickets: Dominio (reglas y estados), Aplicación (casos de uso, validación), Infraestructura (EF Core, adaptadores) y Api (controllers, autorización por políticas).
- **Worker en segundo plano** (`BackgroundService` en el mismo repositorio): procesa el *outbox*, envía notificaciones y refresca la caché de datos del legado.
- **SQL Server** como base transaccional; **cola de mensajes** (RabbitMQ o Azure Service Bus) para desacoplar notificaciones e integraciones.

### Persistencia y auditoría

- EF Core con migraciones versionadas; índices por `(Estado, Prioridad, FechaCreacion)`, por `NumeroGuia` y por `ResponsableId`. 10.000 filas/día son ~3,6 millones al año: SQL Server lo maneja sin particionar, pero se deja preparada la partición por mes y un proceso de archivado.
- **Auditoría en la misma transacción**: un `SaveChangesInterceptor` de EF Core registra en `HistorialIncidencia` cada cambio (entidad, id, campo, valor anterior, valor nuevo, usuario, fecha UTC, id de correlación). Al estar en la misma transacción no se puede perder un cambio sin su registro. El usuario de la aplicación solo tiene permiso de `INSERT` sobre esa tabla. Como respaldo legal se puede activar **Temporal Tables** de SQL Server.
- **Patrón Outbox**: el evento "incidencia asignada" se guarda en una tabla `Outbox` junto con el cambio; el worker lo publica en la cola. Así nunca se notifica algo que no se guardó, ni se guarda algo sin notificar.
- **Concurrencia optimista** con `rowversion`: si dos supervisores cambian la misma incidencia, el segundo recibe 409 y ve la versión actual.

### Integración con el legado (solo lectura)

1. **Interpretar su estructura**: revisar el código Java (entidades JPA/Hibernate, mapeos, DTOs de sus servicios), su esquema de base de datos y sus contratos (WSDL/OpenAPI) para construir un mapa de equivalencias (por ejemplo `ENTREGA.NRO_GUIA` → `NumeroGuia`).
2. **Capa anticorrupción** (`IntegracionLegado`): una interfaz `IServicioEntregas` en Aplicación y un adaptador en Infraestructura que traduce el modelo del legado al nuestro. El resto del sistema nunca ve nombres ni formatos del legado.
3. **Lectura bajo demanda con caché**: consulta REST (o vista de solo lectura) con *timeout* corto, reintentos con *backoff* y *circuit breaker* (Polly / `Microsoft.Extensions.Http.Resilience`); el resultado se guarda en caché (Redis o memoria) unos minutos.
4. **Degradación controlada**: si el legado no responde, la incidencia se registra con el número de guía y queda marcada "datos de entrega pendientes"; el worker la completa cuando el legado vuelve.
5. Si el legado no tiene API, se usa una **réplica de lectura** o un proceso *batch* nocturno que copia catálogos (clientes, rutas, centros) a tablas de referencia.

### Errores y observabilidad

- Errores con **ProblemDetails (RFC 7807)** y un manejador global, igual que en la API de tickets: 400 validación, 401/403 seguridad, 404, 409 conflicto de estado o concurrencia, 429 límite superado, 503 legado no disponible, 500 sin detalles internos y con `traceId`.
- **OpenTelemetry** en API, worker y gateway: trazas distribuidas (front → gateway → API → SQL / legado / cola), métricas y logs estructurados con Serilog. Exportación a Application Insights o a Grafana (Loki, Tempo, Prometheus).
- Métricas de negocio: incidencias creadas por hora y tipo, tiempo medio hasta asignación y hasta resolución, incidencias vencidas por SLA. Métricas técnicas: latencia p95, tasa de errores 5xx, estado del *circuit breaker* del legado, largo de la cola.
- Alertas: 5xx > 1 % durante 5 minutos, legado caído más de 10 minutos, cola con más de 1.000 mensajes, p95 > 500 ms. *Health checks* `/health/live` y `/health/ready`.

## C) Decisiones de arquitectura (ADR)

Cada ADR también está como archivo propio en [`adr/`](adr/).

### ADR-01: Monolito modular en lugar de microservicios

- **Contexto**: equipo pequeño, releases quincenales, 10.000 incidencias/día (carga moderada) y un dominio todavía en descubrimiento.
- **Decisión**: un solo servicio .NET desplegable, dividido en módulos con límites claros (proyectos y carpetas por módulo, comunicación por interfaces y eventos internos), más un worker para tareas asíncronas.
- **Consecuencias (+)**: un solo pipeline, transacciones locales (auditoría y outbox en la misma transacción), depuración y despliegue simples, menor costo de infraestructura.
- **Consecuencias (−)**: se escala todo junto; un error grave puede afectar a todos los módulos. Mitigación: límites de módulo respetados desde el inicio para poder extraer un microservicio (por ejemplo, integración con el legado) si la carga o el equipo crecen.

### ADR-02: JWT (OIDC) para la API en lugar de cookies de sesión

- **Contexto**: la API la consumen el front web y terceros; se exige autenticación y autorización por rol.
- **Decisión**: tokens **JWT** emitidos por el proveedor de identidad corporativo (OIDC con *Authorization Code + PKCE* para el front y *client credentials* para terceros), con roles en los *claims* y políticas de autorización en ASP.NET Core.
- **Consecuencias (+)**: un único mecanismo para web y terceros, API sin estado (escala horizontal sin sesión compartida), no se gestionan contraseñas, roles centralizados.
- **Consecuencias (−)**: un token robado sirve hasta que expira; se usan tokens de vida corta (5–15 min) con *refresh token* rotativo, almacenados en memoria y no en `localStorage`. Más configuración inicial que una cookie.

## D) Enfoque ágil: sprint de 2 semanas

**Objetivo del sprint**: un operador puede registrar una incidencia ligada a una entrega real y un supervisor puede verla, asignarla y cambiar su estado, todo auditado.

| # | Historia de usuario | Estimación |
|---|---|---|
| HU-01 | Como **operador** quiero registrar una incidencia indicando la guía, el tipo y la descripción para que el equipo pueda gestionar la entrega fallida. | 5 pts (M) |
| HU-02 | Como **operador** quiero ver los datos de la entrega (cliente, dirección, ruta) al escribir la guía para no tener que buscarlos en el portal legado. | 8 pts (L) |
| HU-03 | Como **supervisor** quiero ver un listado filtrable y paginado de incidencias para priorizar el trabajo del día. | 5 pts (M) |
| HU-04 | Como **supervisor** quiero cambiar el estado de una incidencia siguiendo el flujo permitido para reflejar su avance real. | 3 pts (S) |
| HU-05 | Como **supervisor** quiero asignar un responsable a una incidencia para que alguien se haga cargo de ella. | 3 pts (S) |
| HU-06 | Como **auditor** quiero consultar el historial de cambios de una incidencia para saber quién hizo qué y cuándo. | 5 pts (M) |
| HU-07 | Como **usuario** quiero iniciar sesión con mi cuenta corporativa para acceder solo a lo que mi rol permite. | 5 pts (M) |
| HU-08 | Como **equipo de operaciones** quiero logs, trazas y métricas básicas para detectar fallas antes que los usuarios. | 3 pts (S) |

**Total: 37 puntos** (velocidad de referencia del equipo: 35–40).

### Criterios de aceptación

**HU-01 · Registrar incidencia**

1. Dado un operador autenticado, cuando envía guía, tipo y una descripción de 10 a 2000 caracteres, entonces la incidencia se crea en estado *Registrada*, con su usuario como creador, y se muestra su número.
2. Dado que falta un campo obligatorio o excede su longitud, cuando intenta guardar, entonces ve el mensaje junto al campo y no se crea nada.
3. Dado que la guía no existe en el legado, cuando intenta guardar, entonces ve "La guía no existe" y no se crea la incidencia.
4. Dado que el legado no responde, cuando guarda, entonces la incidencia se crea marcada "datos de entrega pendientes".
5. La creación queda registrada en el historial de auditoría.

**HU-04 · Cambiar estado**

1. Dado un supervisor, cuando cambia una incidencia *Asignada* a *En atención*, entonces el estado se actualiza y el historial guarda el valor anterior, el nuevo, el usuario y la fecha.
2. Dado una transición no permitida (por ejemplo *Registrada* → *Cerrada* sin resolución), entonces la API responde 409 y la pantalla explica por qué.
3. Dado un usuario con rol *Operador*, cuando intenta cambiar el estado, entonces la API responde 403 y la interfaz no muestra el botón.
4. Dado que otro supervisor modificó la incidencia antes, cuando guarda, entonces recibe un aviso de conflicto y ve los datos actualizados.

### Riesgos

| Riesgo | Impacto | Mitigación |
|---|---|---|
| La interfaz de lectura del legado no está documentada o es lenta. | Alto: bloquea HU-02. | *Spike* de 2 días al inicio del sprint; adaptador detrás de una interfaz con un simulador (*stub*) para no frenar al resto. |
| Retraso en el alta de la aplicación en el proveedor de identidad y en la definición de roles. | Medio: bloquea HU-07. | Pedirlo el día 1; mientras tanto usar autenticación de desarrollo (como el `X-User` de la API de tickets) detrás de la misma interfaz. |
| Reglas del flujo de estados ambiguas o cambiantes. | Medio: retrabajo. | Validar el diagrama de estados con el *Product Owner* en el *refinement*; reglas en una sola clase del dominio con pruebas unitarias. |
| Volumen de auditoría y picos de carga mayores a lo estimado. | Medio: lentitud. | Prueba de carga con k6 al final del sprint; índices y partición preparados. |
| Datos personales de destinatarios expuestos a terceros. | Alto: legal. | Revisión de campos por rol, enmascarado en la API de terceros y revisión de seguridad antes del release. |
