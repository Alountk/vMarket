# Seguridad

## Registro de incidente histórico

Un informe anterior del repositorio registró una posible exposición de credenciales de producción en un archivo de entorno. Se quitaron de este documento los valores, usuarios, hosts y otros datos operativos sensibles. El repositorio por sí solo no permite confirmar si las credenciales se rotaron ni si se revisaron los registros de acceso.

**Acción operativa pendiente de confirmar:** el responsable de infraestructura debe verificar la rotación de credenciales de almacenamiento, base de datos y firma JWT; revisar accesos desde el periodo afectado; y actualizar el gestor de secretos y el stack desplegado. Si no se puede acreditar la rotación, tratar los valores históricos como comprometidos y rotarlos antes de reutilizar el servicio.

No se debe copiar ningún secreto histórico desde commits, logs o copias del informe. Los JWT firmados con una clave anterior dejarán de validarse tras cambiar la clave.

## Controles visibles en este repositorio

- `.gitignore` excluye `.env`, `.env.local` y otros `.env.*`; permite `.env.example` y `.env.portainer.example`.
- Los archivos de ejemplo deben contener solo placeholders y configuración local ficticia.
- `Videogames.API` rechaza claves JWT menores a 32 bytes.
- El workflow de CI ejecuta Gitleaks y falla si detecta un secreto en el árbol actual del checkout.
- `.gitleaks.toml` conserva las reglas por defecto y permite únicamente los tags de imágenes generados en los dos manifiestos de deploy.
- El checkout de CI usa profundidad 1. Este escaneo no revisa el historial completo de Git ni sustituye la auditoría histórica de credenciales.

Estos controles no prueban que el historial de Git esté libre de secretos. Una credencial eliminada de la rama actual puede seguir presente en commits anteriores; coordina la revisión histórica y cualquier reescritura con quienes consumen el repositorio.

## Manejo de secretos

- Usa un gestor de secretos para producción y GitHub Actions Secrets/Variables según corresponda.
- No pongas secretos en documentación, issues, comandos compartidos, logs ni variables `NEXT_PUBLIC_*`.
- Si un secreto se publica, revócalo o rótalo primero; borrar el archivo no invalida el valor expuesto.
- Evita registrar tokens, contraseñas o cadenas de conexión en logs.
