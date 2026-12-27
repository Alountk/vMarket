# Estado del proyecto

Revisión del repositorio: **27 de diciembre de 2026**. Esta revisión es estática; no confirma la salud del despliegue ni el estado de servicios externos.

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
| Chat | Implementado con PostgreSQL | API, SignalR, cliente web y pantallas; no hay servicio de chat registrado en el fallback en memoria |
| Google/Apple | Parcial | Hay endpoints/andamiaje; UI social desactivada hasta configurar proveedores |
| Dashboard de actividad | Pendiente | Favoritos e historial de compra/intercambio no forman parte del dashboard actual |
| Pagos | Pendiente | No hay checkout integrado |
| Búsqueda avanzada | Pendiente | Falta búsqueda de texto completo y filtros facetados |
| Recuperación y respaldo de imágenes | Pendiente de operación | Existe herramienta de auditoría; falta acreditar recuperación, retención y simulacro de restauración |

## CI y entrega

- `.github/workflows/ci.yml` restaura, compila y ejecuta pruebas .NET; para frontend ejecuta `npm ci` y lint.
- Las pruebas Playwright continúan con `continue-on-error`, por lo que un fallo E2E no hace fallar el workflow.
- CI no tiene un paso dedicado de `next build`; la build web sí se ejecuta al construir la imagen Docker de release.
- `.github/workflows/docker-release.yml` publica imágenes versionadas y actualiza los manifiestos de deploy.
- `deploy/release.json` apunta a `main-60-273fd3d`. El HEAD revisado (`5e07403`) es una actualización del manifest; el tag indicado corresponde al código de aplicación desplegable que la release workflow registró.
- No se consultó el servicio en producción. La presencia de un tag o manifiesto no acredita que el despliegue esté sano o actualizado.

## Riesgos y deuda visible

1. **Credenciales e incidente previo:** `SECURITY.md` registra una exposición de secretos y no demuestra que la rotación esté completada. Confirmar rotación con los operadores y revisar accesos/logs. No usar valores del informe antiguo.
2. **Pruebas E2E no bloqueantes:** los fallos pueden quedar como advertencia y no impedir merge/release.
3. **Modo en memoria incompleto:** no registra implementación de `IChatService`; el chat requiere configuración PostgreSQL.
4. **Autorización de SignalR:** `ChatHub.JoinConversation` agrega la conexión al grupo por ID sin comprobar que el usuario sea participante. Validar membresía en el servidor antes de permitir la suscripción.
5. **Documentación histórica desactualizada:** se consolidó el roadmap en este archivo; cualquier cambio de alcance debe actualizar aquí la tabla y los próximos pasos.
6. **Servicios externos necesarios:** SMTP, RAWG, OAuth y almacenamiento dependen de configuración externa y no se validan solo leyendo el repositorio.

## Roadmap propuesto

1. Confirmar rotación de credenciales, estado de acceso y controles de secretos.
2. Hacer que CI falle cuando fallen Playwright y la build de producción web.
3. Ejecutar y documentar auditoría de imágenes en el entorno real; definir respaldo y restauración.
4. Definir alcance del dashboard de actividad y de búsqueda avanzada.
5. Activar OAuth y pagos cuando existan credenciales, requisitos de producto y pruebas de extremo a extremo.
