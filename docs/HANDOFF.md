# Handoff de vMarket

Punto de entrada para retomar trabajo en el repositorio. Estado revisado el 28 de diciembre de 2026; no se verificó el despliegue en vivo.

## Primero

1. Revisar [estado y roadmap](PROJECT_STATUS.md).
2. Confirmar con operaciones que los secretos mencionados históricamente en [SECURITY.md](../SECURITY.md) se rotaron y que se revisaron los registros de acceso. Un escaneo local de 276 commits encontró dos coincidencias sin mostrar valores: un JWT de pruebas E2E y otra referencia histórica en `SECURITY.md`. El repositorio no puede confirmar rotación ni revisión de accesos; no copies valores detectados a issues o logs.
3. La auditoría real de imágenes necesita `AUDIT_DB_CONNECTION_STRING` y `AUDIT_MINIO_ENDPOINT`, `AUDIT_MINIO_USER`, `AUDIT_MINIO_SECRET` y `AUDIT_MINIO_BUCKET`. No hay variables `AUDIT_*` disponibles en el entorno local actual.
4. El fallback en memoria incluye chat para desarrollo local; sus conversaciones y mensajes se pierden al reiniciar. Usa PostgreSQL si necesitas persistencia.

## Comandos habituales

```bash
dotnet restore Videogames.sln
dotnet build Videogames.sln
dotnet test Videogames.sln

cd Videogames.Web
npm ci
npm run lint
npm run build
npm run test:e2e
```

Playwright configura sus servidores en los puertos API `5017` y web `3100`. Evita reutilizar procesos locales si el resultado debe ser reproducible.

## Despliegue

- Para desarrollo local: `docker-compose.yml`.
- Para un stack remoto manual: `docker-compose.deploy.yml`.
- Para Arcane/Portainer siguiendo la versión publicada: `deploy/arcane-stack.yml`.
- Versión de imagen: consulta `deploy/release.json` para el tag inmutable más reciente. Confirma el estado del servicio en la plataforma de despliegue antes de asumir que está ejecutándose.

Las variables públicas `NEXT_PUBLIC_*` de la web se insertan durante la build de Docker; cambiar solo variables de runtime en el stack no reconstruye esos valores.

## Documentación a mantener

- Mantén funcionalidades y prioridades en `docs/PROJECT_STATUS.md`.
- Mantén endpoints en `API_ENDPOINTS.md` al cambiar controladores o contratos.
- Mantén instrucciones de desarrollo y despliegue en el README raíz.
- No copies secretos, tokens ni cadenas de conexión a issues, documentación o logs.
