# Estado del proyecto

Revisión del repositorio: **28 de diciembre de 2026**. Esta revisión no confirma la salud del despliegue ni el estado de servicios externos.

## Resumen

vMarket tiene una base full stack amplia y funcionalidades principales implementadas. El código contempla catálogo, autenticación, anuncios, imágenes, dashboard de vendedor y chat. La publicación Docker está automatizada. Sigue siendo necesario cerrar tareas de seguridad/operación y mejorar las señales de CI antes de considerar verificado el estado de producción.

## Funcionalidades

| Área | Estado en el código | Nota |
| --- | --- | --- |
| Catálogo y categorías | Implementado | Consulta pública; hay paginación opcional en la API |
| Registro e inicio de sesión | Implementado | JWT y hash BCrypt |
| Verificación de email | Implementada | Envío/confirmación de código; requisito para publicar e iniciar chat |
| Publicar y administrar anuncios | Implementado | El dashboard lista anuncios del vendedor |
| Imágenes | Implementado | S3/MinIO, URL prefirmada y rutas multipart de compatibilidad |
| Chat | Implementado | API, SignalR, cliente web y pantallas; PostgreSQL persiste conversaciones y el fallback en memoria las pierde al reiniciar |
| Google/Apple | Parcial | Hay endpoints/andamiaje; UI social desactivada hasta configurar proveedores |
| Dashboard de actividad | Pendiente | Favoritos e historial de compra/intercambio no forman parte del dashboard actual |
| Pagos | Pendiente | No hay checkout integrado |
| Búsqueda avanzada | Pendiente | Falta búsqueda de texto completo y filtros facetados |
| Recuperación y respaldo de imágenes | Pendiente de operación | Existe herramienta de auditoría; falta acreditar recuperación, retención y simulacro de restauración |

## CI y entrega

- `.github/workflows/ci.yml` restaura, compila y ejecuta pruebas .NET; para frontend ejecuta `npm ci`, lint, build de producción y pruebas Playwright bloqueantes.
- El mismo workflow escanea el árbol actual con Gitleaks y falla al detectar un secreto. Solo se permite el patrón de tags versionados de las imágenes; el checkout superficial no audita el historial completo.
- `.github/workflows/docker-release.yml` publica imágenes versionadas y actualiza los manifiestos de deploy.
- `deploy/release.json` contiene el tag inmutable de la última release que terminó de publicar CI. Ese valor cambia con cada push a `main`; no acredita por sí solo la salud del servicio.
- No se consultó el servicio en producción. La presencia de un tag o manifiesto no acredita que el despliegue esté sano o actualizado.

## Riesgos y deuda visible

1. **Credenciales e incidente previo:** `SECURITY.md` registra una exposición histórica. Gitleaks 8.30.1 revisó localmente los 276 commits disponibles y halló dos coincidencias sin mostrar valores: un JWT de pruebas E2E y otra referencia histórica en `SECURITY.md`. El escaneo actual de CI usa checkout superficial y no cubre historia completa. Operaciones debe confirmar rotación y revisión de accesos; no se verificó si la referencia histórica representa una credencial activa.
2. **Datos volátiles en desarrollo:** el fallback en memoria permite chat, pero conversaciones y mensajes se pierden al reiniciar.
3. **Autorización de recursos y chat:** aplicado mediante el PR #30, ya squash-mergeado con CI verde. Los controles limitan perfiles al usuario autenticado, escrituras de anuncios al vendedor y operaciones de chat a participantes.
4. **Documentación histórica desactualizada:** se consolidó el roadmap en este archivo; cualquier cambio de alcance debe actualizar aquí la tabla y los próximos pasos.
5. **Servicios externos necesarios:** SMTP, RAWG, OAuth y almacenamiento dependen de configuración externa y no se validan solo leyendo el repositorio.

## Roadmap propuesto

1. Confirmar con operaciones la rotación de credenciales históricas y revisión de accesos/logs.
2. Determinar si la referencia histórica de `SECURITY.md` era una credencial y coordinar cualquier reescritura con consumidores del repositorio.
3. Ejecutar la auditoría de imágenes en el entorno real con configuración de DB y MinIO; definir respaldo y restauración. Esa configuración no está disponible en el entorno local actual.
4. Definir alcance del dashboard de actividad y de búsqueda avanzada.
5. Activar OAuth y pagos cuando existan credenciales, requisitos de producto y pruebas de extremo a extremo.
