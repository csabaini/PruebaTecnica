# ADR-01: Monolito modular en lugar de microservicios

- **Estado**: aceptada
- **Origen**: caso de análisis de la Parte 4 ([caso-analisis-incidencias.md](../caso-analisis-incidencias.md))

## Contexto

Equipo pequeño, releases quincenales, 10.000 incidencias/día (carga moderada) y un dominio todavía en descubrimiento.

## Decisión

Un solo servicio .NET desplegable, dividido en módulos con límites claros (proyectos y carpetas por módulo, comunicación por interfaces y eventos internos), más un worker para tareas asíncronas.

## Consecuencias

- **(+)** Un solo pipeline, transacciones locales (auditoría y outbox en la misma transacción), depuración y despliegue simples, menor costo de infraestructura.
- **(−)** Se escala todo junto; un error grave puede afectar a todos los módulos. Mitigación: límites de módulo respetados desde el inicio para poder extraer un microservicio (por ejemplo, integración con el legado) si la carga o el equipo crecen.
