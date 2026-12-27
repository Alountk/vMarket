# Comprobación manual de flujos

## Requisitos

- API activa (habitualmente `http://localhost:5017`).
- Frontend activo (habitualmente `http://localhost:3000`).
- PostgreSQL y MinIO/S3 si se van a probar persistencia y carga de imágenes.
- SMTP configurado para recibir códigos de verificación. Si no está configurado, el envío de email no se puede validar de extremo a extremo.

## Flujos

1. **Explorar catálogo:** abre la portada, entra en una categoría y abre el detalle de un anuncio.
2. **Registro y verificación:** crea una cuenta, solicita el código de email y confírmalo en `/register/confirm`.
3. **Inicio de sesión:** entra con la cuenta y comprueba el estado de sesión en la navegación.
4. **Publicar anuncio:** con email verificado, abre `/create`, completa datos y guarda. Revisa el anuncio en catálogo y en `/dashboard`.
5. **Conversación:** desde el detalle de otro vendedor inicia una conversación; abre `/messages`, selecciona el hilo y envía un mensaje. Se requiere PostgreSQL.
6. **Perfil:** abre `/profile`, actualiza datos permitidos y comprueba el resultado.
7. **Imágenes:** publica un anuncio con imagen y verifica previsualización y persistencia. El flujo requiere MinIO/S3.

## Comprobaciones automáticas

Desde la carpeta del frontend:

```bash
npm run lint
npm run build
npm run test:e2e
```

Playwright inicia web en `3100` y API en `5017`. Algunos escenarios dependen de la configuración de base de datos, email y almacenamiento. Los botones de acceso social están desactivados hasta configurar los proveedores.
