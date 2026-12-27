# Auditoría y operaciones de imágenes

Herramienta: `tools/ImageRecoveryAudit`. Ejecuta las operaciones desde la raíz del repositorio. Antes de ejecutar un modo que escriba objetos o actualice referencias, genera backup y revisa el resultado dry-run.

## Modos

| `AUDIT_MODE` | Qué hace | Variables requeridas |
| --- | --- | --- |
| `all` (por defecto) | Auditoría de almacenamiento y assets frontend | DB + MinIO/S3 |
| `storage` | Compara claves referenciadas en PostgreSQL con objetos en MinIO/S3 | DB + MinIO/S3 |
| `frontend-assets` | Compara referencias `/assets/...` con archivos públicos locales | Ninguna |
| `recover` | Recupera objetos desde un directorio local usando el CSV de imágenes faltantes | MinIO/S3 + directorio de origen |
| `migrate-external` | Copia imágenes desde URLs externas a MinIO/S3 y actualiza referencias en DB | DB + MinIO/S3 |
| `sync-frontend-assets` | Sincroniza `Videogames.Web/public/assets` con MinIO/S3 | MinIO/S3 |

Variables comunes de storage: `AUDIT_MINIO_ENDPOINT`, `AUDIT_MINIO_USER`, `AUDIT_MINIO_SECRET`, `AUDIT_MINIO_BUCKET`. La región por defecto es `us-east-1`; `AUDIT_MINIO_USE_SSL` por defecto es `false`.

Variables de DB: `AUDIT_DB_CONNECTION_STRING`.

## Auditoría

```bash
make audit-images
```

El modo `all` produce archivos bajo `audit-output/`:

- `image-recovery-audit.json` y `missing-image-references.csv`
- `frontend-assets-audit.json`, `missing-frontend-assets.csv` y `unused-frontend-assets.csv`

Configura las variables requeridas en el entorno antes de ejecutar. Evita poner secretos directamente en comandos que puedan quedar en el historial del shell.

## Recuperación de objetos faltantes

Requiere además `AUDIT_RECOVERY_SOURCE_DIR`. Por defecto usa `audit-output/missing-image-references.csv`; cambia la ruta con `AUDIT_RECOVERY_MISSING_CSV`.

```bash
AUDIT_MODE=recover dotnet run --project tools/ImageRecoveryAudit/ImageRecoveryAudit.csproj
```

Por defecto solo simula. Para subir objetos, establece `AUDIT_RECOVERY_APPLY=true` tras revisar el CSV y el resultado del dry-run. `AUDIT_OUTPUT_DIR` cambia la carpeta de reportes.

## Migración de URLs externas

```bash
AUDIT_MODE=migrate-external dotnet run --project tools/ImageRecoveryAudit/ImageRecoveryAudit.csproj
```

Por defecto simula sin subir objetos ni actualizar la base de datos. `AUDIT_EXTERNAL_ALLOWED_HOSTS` limita los hosts externos (lista separada por comas; vacío permite todos). `AUDIT_EXTERNAL_KEY_PREFIX` usa `external` por defecto. Solo para aplicar un plan revisado, establece `AUDIT_EXTERNAL_MIGRATION_APPLY=true`.

## Sincronización de assets frontend

```bash
AUDIT_MODE=sync-frontend-assets dotnet run --project tools/ImageRecoveryAudit/ImageRecoveryAudit.csproj
```

Por defecto simula. Para subir, establece `AUDIT_ASSETS_SYNC_APPLY=true`. Opciones: `AUDIT_FRONTEND_PUBLIC_DIR` (por defecto `Videogames.Web/public`) y `AUDIT_ASSETS_SYNC_PREFIX` (por defecto vacío).
