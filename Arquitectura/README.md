# Arquitectura · Mesa de Ayuda

| Archivo | Contenido |
|---|---|
| [`caso-analisis-incidencias.md`](caso-analisis-incidencias.md) | Parte 4 del examen: requerimientos, propuesta técnica, 2 ADRs y plan de sprint. |
| [`diagramas/`](diagramas/) | Diagramas en Mermaid (`.mmd`, editables), `.svg` y `.png`. |
| [`adr/`](adr/) | ADR-01 (monolito modular) y ADR-02 (JWT/OIDC) como archivos propios. |

## Diagramas

| # | Diagrama | Qué muestra |
|---|---|---|
| 01 | Contexto | Quién usa el sistema y con qué se comunica. |
| 02 | Contenedores | Qué corre en el navegador y qué en el servidor, y cómo viaja una petición. |
| 03 | Capas del backend | Domain, Application, Infrastructure y Api, con la dirección de las dependencias. |
| 04 | Estructura del front-end | Carpetas `core/`, `shared/` y `features/tickets/` de la app Angular. |
| 05 | Modelo de datos | Users, Tickets y Comments con sus claves (parte 3). |
| 06 | Flujo: crear ticket | Diagrama de secuencia desde el formulario hasta la base de datos, con los casos de error. |
| 07 | Estados del ticket | Transiciones permitidas (Open → InProgress → Resolved → Closed). |
| 08 | Incidencias (alto nivel) | Propuesta para el caso de logística: gateway, monolito modular, cola, capa anticorrupción y observabilidad. |

### Vista rápida (GitHub dibuja Mermaid automáticamente)

```mermaid
flowchart LR
    persona["Persona"] --> app["App web Angular"]
    app -->|"HTTP/JSON + X-User"| api["API REST .NET 8"]
    api -->|"EF Core"| bd[("Base de datos")]
```

Para regenerar las imágenes después de editar un `.mmd`:

```bash
npx -p @mermaid-js/mermaid-cli mmdc -c diagramas/config.json -i diagramas/02-contenedores.mmd -o diagramas/02-contenedores.png -s 2 -b white
```
