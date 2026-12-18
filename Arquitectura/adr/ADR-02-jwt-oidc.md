# ADR-02: JWT (OIDC) para la API en lugar de cookies de sesión

- **Estado**: aceptada
- **Origen**: caso de análisis de la Parte 4 ([caso-analisis-incidencias.md](../caso-analisis-incidencias.md))

## Contexto

La API la consumen el front web y terceros; se exige autenticación y autorización por rol.

## Decisión

Tokens **JWT** emitidos por el proveedor de identidad corporativo (OIDC con *Authorization Code + PKCE* para el front y *client credentials* para terceros), con roles en los *claims* y políticas de autorización en ASP.NET Core.

## Consecuencias

- **(+)** Un único mecanismo para web y terceros, API sin estado (escala horizontal sin sesión compartida), no se gestionan contraseñas, roles centralizados.
- **(−)** Un token robado sirve hasta que expira; se usan tokens de vida corta (5–15 min) con *refresh token* rotativo, almacenados en memoria y no en `localStorage`. Más configuración inicial que una cookie.
