# vMarket Web

Frontend de vMarket, construido con Next.js App Router, React y TypeScript. Incluye catálogo, páginas de producto, registro e inicio de sesión, publicación de anuncios, dashboard de vendedor y mensajería.

## Desarrollo

Desde esta carpeta:

```bash
npm ci
npm run dev
```

Configura `NEXT_PUBLIC_API_URL` para apuntar a la API, normalmente `http://localhost:5017/api`. La aplicación de desarrollo suele estar en `http://localhost:3000`.

## Comprobaciones

```bash
npm run lint
npm run build
npm run test:e2e
```

Playwright levanta la web en el puerto `3100` y la API en `5017`, según `playwright.config.ts`. Necesita el SDK de .NET y los servicios que requieran los escenarios.

Para setup completo, arquitectura y despliegue, consulta el [README del repositorio](../README.md). Para el estado actual y el roadmap, consulta [docs/PROJECT_STATUS.md](../docs/PROJECT_STATUS.md).
