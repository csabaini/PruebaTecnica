# Base de datos (Parte 3 del examen)

Scripts del modelo de datos de la mesa de ayuda: **Users**, **Tickets** y **Comments**.

## Relación con el backend

Los scripts describen exactamente el mismo esquema que crea la API con Entity Framework Core (migración `CreacionInicial`, en `src/HelpDesk.Infrastructure/Persistencia/Migraciones`).
Si el modelo cambia, el código C#, la migración y estos scripts deben cambiar en el mismo commit; por eso viven en el mismo repositorio que el backend.

## Contenido

| Archivo | Qué hace | Parte del examen |
|---|---|---|
| `sqlserver/01_crear_tablas.sql` | Crea la base `MesaAyuda` y las tablas con PK, FK, `UNIQUE`, `CHECK` y valores por defecto | A |
| `sqlserver/02_indices.sql` | Índices propuestos | C |
| `sqlserver/03_datos_ejemplo.sql` | 3 usuarios, 8 tickets y 4 comentarios para probar las consultas | — |
| `sqlserver/04_consultas.sql` | Las 4 consultas pedidas | B |
| `sqlserver/05_validar_performance.sql` | `STATISTICS IO/TIME`, uso de índices y sugerencias de índices faltantes | C |
| `sqlserver/06_antipatrones.sql` | Dos antipatrones y su versión corregida, para comparar lecturas | C |
| `sqlite/01..05` | Las mismas piezas en SQLite (el motor que usa la API) | A, B, C |

Todos los scripts de SQL Server se probaron en SQL Server 2022 (intercalación `Modern_Spanish_CI_AS`) y los de SQLite en SQLite 3 y contra el archivo `helpdesk.db` que genera la API.

## Cómo ejecutarlos

**SQL Server** (SSMS, Azure Data Studio o `sqlcmd`): ejecutar los archivos de `sqlserver/` en orden, del 01 al 06.

```bash
sqlcmd -S localhost -E -i sqlserver/01_crear_tablas.sql -i sqlserver/02_indices.sql -i sqlserver/03_datos_ejemplo.sql -i sqlserver/04_consultas.sql
```

**SQLite**: con [DB Browser for SQLite](https://sqlitebrowser.org/) o con la consola `sqlite3`.

```bash
sqlite3 prueba.db < sqlite/01_crear_tablas.sql
sqlite3 prueba.db < sqlite/02_indices.sql
sqlite3 prueba.db < sqlite/03_datos_ejemplo.sql
sqlite3 prueba.db < sqlite/04_consultas.sql
```

Las consultas `sqlite/04_consultas.sql` también se pueden correr directamente sobre `src/HelpDesk.Api/helpdesk.db` después de arrancar la API.

## Parte A: modelo

```
Users (1) ──< (N) Tickets (1) ──< (N) Comments
  │                                    │
  └──────────────< (N) ────────────────┘   (Comments.CreatedById)
```

| Tabla | Columna | Tipo SQL Server | Regla |
|---|---|---|---|
| Users | Id | `UNIQUEIDENTIFIER` | PK |
| | Email | `NVARCHAR(150)` | obligatorio, único |
| | DisplayName | `NVARCHAR(100)` | obligatorio |
| | CreatedAt | `DATETIME2(3)` | UTC |
| Tickets | Id | `UNIQUEIDENTIFIER` | PK |
| | Title | `NVARCHAR(120)` | 5 a 120 caracteres |
| | Description | `NVARCHAR(2000)` | 10 a 2000 caracteres |
| | Priority | `TINYINT` | 1 Low, 2 Medium, 3 High, 4 Critical |
| | Status | `TINYINT` | 1 Open, 2 InProgress, 3 Resolved, 4 Closed |
| | CreatedAt / UpdatedAt | `DATETIME2(3)` | UTC, `UpdatedAt >= CreatedAt` |
| | CreatedById | `UNIQUEIDENTIFIER` | FK → Users.Id |
| Comments | Id | `UNIQUEIDENTIFIER` | PK |
| | TicketId | `UNIQUEIDENTIFIER` | FK → Tickets.Id, `ON DELETE CASCADE` |
| | Text | `NVARCHAR(1000)` | 2 a 1000 caracteres |
| | CreatedAt | `DATETIME2(3)` | UTC |
| | CreatedById | `UNIQUEIDENTIFIER` | FK → Users.Id |

Decisiones:

- **GUID como clave.** La API genera el `Id` antes de guardar (útil para devolver `Location` y para integraciones). En SQL Server el valor por defecto es `NEWSEQUENTIALID()` para que los inserts manuales no fragmenten el índice clúster.
- **Prioridad y estado como `TINYINT` + `CHECK`.** Ocupan 1 byte y se ordenan por su valor real (Critical > High), cosa que no pasa si se guardan como texto. Los `CHECK` impiden valores fuera del enum aunque alguien inserte a mano.
- **`NVARCHAR`** porque los textos llevan tildes y ñ.
- **`DATETIME2(3)` en UTC**: precisión de milisegundos, sin zona horaria ambigua; el front convierte a la hora local.
- **`ON DELETE CASCADE` solo en Comments → Tickets**: un comentario no tiene sentido sin su ticket. Hacia Users es `NO ACTION/RESTRICT`: borrar un usuario no debe borrar historial.
- **Email único**: es la identidad que llega en el header `X-User`.

## Parte B: consultas

Todas están en `04_consultas.sql` y usan `JOIN`, `GROUP BY` y paginación (`OFFSET/FETCH` en SQL Server, `LIMIT/OFFSET` en SQLite).

1. **Listado paginado por Status y Priority** con total de comentarios (`LEFT JOIN Comments` + `COUNT(c.Id)`) y nombre del creador (`INNER JOIN Users`). `COUNT(*) OVER ()` devuelve el total de filas para pintar la paginación sin una segunda consulta. Los filtros aceptan `NULL` (= todos) y `OPTION (RECOMPILE)` evita que el plan de un filtro se reutilice para otro.
2. **Top 5 usuarios con más tickets en el último mes**: `JOIN` Users–Tickets, filtro `CreatedAt >= DATEADD(MONTH, -1, …)`, `GROUP BY` usuario y `TOP (5)` ordenado por cantidad.
3. **Búsqueda de `q` en Title o Description**: `LIKE '%q%'`, escapando `%`, `_` y `[` para que el texto del usuario no se interprete como comodín. No distingue mayúsculas porque la intercalación de la base es `CI` (*case-insensitive*); en SQLite `LIKE` ya ignora mayúsculas en ASCII.
4. **Tickets atrasados**: `CreatedAt < ahora - X días` y `Status <> 4 (Closed)`, con días abiertos, creador y comentarios.

## Parte C: performance

### Índices propuestos

1. **`IX_Tickets_Status_Priority_CreatedAt (Status, Priority, CreatedAt DESC) INCLUDE (Title, CreatedById)`**
   La pantalla principal filtra por estado y prioridad y ordena por fecha. Con este índice SQL Server hace un *Index Seek* directo a las filas del filtro, ya ordenadas, y lee solo las 10 de la página; sin él recorre toda la tabla y ordena en memoria. El `INCLUDE` evita volver a la tabla (*Key Lookup*) por el título.
2. **`IX_Comments_TicketId_CreatedAt (TicketId, CreatedAt)`**
   SQL Server **no** crea índices sobre claves foráneas automáticamente. Sin este índice, contar o listar comentarios de un ticket recorre toda la tabla `Comments`, y borrar un ticket (cascada) también. Con `CreatedAt` como segunda columna, el detalle del ticket obtiene los comentarios ya ordenados.

Complementarios (también en `02_indices.sql`): `IX_Tickets_CreatedById_CreatedAt` para el top 5 de usuarios y `IX_Comments_CreatedById` para la FK hacia usuarios.

### Cómo validar la mejora

1. **Plan de ejecución real** (SSMS: *Include Actual Execution Plan*, Ctrl+M): comparar antes y después. Buscar que *Clustered Index Scan* + *Sort* pase a *Index Seek* sin *Sort*, y que desaparezcan los *Key Lookup*.
2. **`SET STATISTICS IO ON` / `SET STATISTICS TIME ON`** (`05_validar_performance.sql`): comparar *logical reads* y tiempo de CPU de la misma consulta con y sin el índice. Menos lecturas lógicas = menos páginas tocadas.
3. **Estadísticas actualizadas** (`UPDATE STATISTICS … WITH FULLSCAN`) antes de medir, para que el optimizador estime bien.
4. **Uso real**: `sys.dm_db_index_usage_stats` muestra *seeks* vs *scans* y cuánto cuesta mantener cada índice (`user_updates`); `sys.dm_db_missing_index_details` sugiere índices faltantes. En producción, **Query Store** permite comparar el antes/después con carga real.
5. Probar con volumen: con 8 filas todo es instantáneo; generar decenas de miles de tickets antes de medir.

En SQLite el equivalente es `EXPLAIN QUERY PLAN` (`sqlite/05_validar_performance.sql`): debe decir `SEARCH … USING INDEX IX_Tickets_Status_Priority_CreatedAt` y no `SCAN`.

### Antipatrones identificados

Ver `06_antipatrones.sql`, que muestra cada caso y su corrección:

- **Funciones sobre columnas filtradas**: `WHERE YEAR(CreatedAt) = 2026 AND MONTH(CreatedAt) = 12` obliga a calcular la función en cada fila y no puede usar el índice (*non-SARGable*). Se reemplaza por un rango: `CreatedAt >= @InicioMes AND CreatedAt < DATEADD(MONTH, 1, @InicioMes)`. Lo mismo pasa con `LOWER(Title) LIKE …`.
- **`SELECT *`**: trae columnas que no se usan (la descripción de 2000 caracteres), impide usar índices de cobertura y rompe el código si cambia la tabla. Se listan solo las columnas necesarias.
- **Subconsultas correlacionadas por fila** para contar comentarios o traer el nombre del creador: se ejecutan una vez por ticket (en la prueba: *Scan count 8* sobre `Comments`). Se reemplazan por `JOIN` + `GROUP BY` (*Scan count 1*).
- **Falta de índice en FK** (`Comments.TicketId`), explicado arriba.
- **`LIKE '%texto%'`** con comodín al inicio no puede usar un índice B-tree. Es aceptable para el volumen de una mesa de ayuda; con mucho volumen se usaría **Full-Text Search** (`CONTAINS`).
- **Paginación profunda con OFFSET**: `OFFSET 100000` igual lee y descarta 100 000 filas. Para listados muy grandes conviene paginación por clave (*keyset*: `WHERE CreatedAt < @UltimaFecha ORDER BY CreatedAt DESC`).
