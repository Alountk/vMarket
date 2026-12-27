# vMarket

Marketplace de videojuegos de segunda mano con API en ASP.NET Core y frontend en Next.js. El repositorio incluye publicación y exploración de anuncios, autenticación, mensajería entre usuarios, almacenamiento de imágenes y despliegue con Docker.

> Estado del repositorio y próximos pasos: [docs/PROJECT_STATUS.md](docs/PROJECT_STATUS.md). Guía para retomar trabajo: [docs/HANDOFF.md](docs/HANDOFF.md).

## Funcionalidades

- Catálogo público con categorías, detalle de producto y búsqueda/autocompletado de videojuegos mediante RAWG.
- Registro, inicio de sesión con JWT y confirmación de email. Google y Apple tienen endpoints preparados, pero los botones de acceso social están desactivados.
- Publicación y gestión de anuncios; dashboard de artículos del vendedor.
- Conversaciones entre compradores y vendedores con historial y actualización en tiempo real mediante SignalR.
- Carga de imágenes a almacenamiento compatible con S3/MinIO, con URLs prefirmadas y fallback multipart.
- Interfaz adaptable a móvil, tema visual propio y pruebas de API y navegador.

## Arquitectura

El backend separa dominio, casos de uso, infraestructura y API:

| Proyecto | Responsabilidad |
| --- | --- |
| `Videogames.Domain` | Entidades, value objects, puertos y reglas de dominio |
| `Videogames.Application` | Servicios de aplicación, DTOs y configuración de casos de uso |
| `Videogames.Infrastructure` | EF Core, PostgreSQL, repositorios, MinIO/S3, SMTP y SignalR |
| `Videogames.API` | Controladores, autenticación, CORS y composición de dependencias |
| `Videogames.Web` | Aplicación Next.js, servicios cliente y pruebas Playwright |
| `Videogames.Tests` | Pruebas automatizadas del backend |

## Requisitos

- .NET SDK 10
- Node.js 20 o superior y npm
- Docker Compose para PostgreSQL y servicios locales

## Desarrollo local

1. Prepara PostgreSQL y MinIO/S3. `docker-compose.yml` inicia la API y la web; no crea contenedor de PostgreSQL ni de MinIO.
2. Para Docker Compose, copia `.env.example` a `.env` y completa los valores. Compose lee ese archivo para sustituir variables. No guardes secretos reales en Git.
3. Si vas a ejecutar la API directamente con `dotnet run`, configura sus valores con variables de entorno o `dotnet user-secrets`; ASP.NET Core no carga `.env` por sí solo. Como mínimo configura `JwtSettings:Secret` y `ConnectionStrings:DefaultConnection` para persistencia.

   ```bash
   dotnet user-secrets set "JwtSettings:Secret" "<secreto-local-de-al-menos-32-bytes>" --project Videogames.API
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<cadena-de-conexion-postgres>" --project Videogames.API
   ```

4. Inicia los servicios del compose local:

   ```bash
   docker compose up -d --build
   ```

5. Si ejecutas la API directamente, aplica migraciones y arráncala:

   ```bash
   dotnet ef database update --project Videogames.Infrastructure --startup-project Videogames.API
   dotnet run --project Videogames.API
   ```

   La configuración de desarrollo habitual expone la API en `http://localhost:5017`.

6. En otra terminal, instala dependencias y arranca la web:

   ```bash
   cd Videogames.Web
   npm ci
   npm run dev
   ```

   La web queda disponible en `http://localhost:3000`.

La API requiere una clave JWT de al menos 32 bytes. Para correo de confirmación configura SMTP. Las cargas de imágenes requieren MinIO/S3. Si no se configura PostgreSQL, el backend usa repositorios en memoria, incluido el chat; los datos se pierden al reiniciar.

## Verificación

```bash
dotnet test Videogames.sln
cd Videogames.Web
npm run lint
npm run build
npm run test:e2e
```

Playwright inicia la API y el frontend en los puertos `5017` y `3100`. Lee [Videogames.Web/WALKTHROUGH.md](Videogames.Web/WALKTHROUGH.md) para una comprobación manual de los flujos principales.

## Docker y despliegue

- `docker-compose.yml`: entorno local, construye desde el código.
- `docker-compose.deploy.yml`: despliegue remoto con variables de imagen.
- `deploy/arcane-stack.yml`: manifiesto fijado a la versión publicada por CI para Arcane/Portainer.

El workflow `Docker Release (Main)` publica tags inmutables `main-<run>-<sha>` en GHCR y actualiza `deploy/release.json` y `deploy/arcane-stack.yml`. Las variables `NEXT_PUBLIC_API_URL` y `NEXT_PUBLIC_IMAGE_BASE_URL` se inyectan durante la build de la imagen web. Consulta `.env.portainer.example` antes de configurar el stack.

## Documentación

- [Estado, roadmap y riesgos conocidos](docs/PROJECT_STATUS.md)
- [Handoff para continuar el desarrollo](docs/HANDOFF.md)
- [Auditoría y recuperación de imágenes](docs/IMAGE_STORAGE_RUNBOOK.md)
- [Referencia de endpoints](API_ENDPOINTS.md)
- [Política e historial de seguridad](SECURITY.md)
- [README del frontend](Videogames.Web/README.md)

## Licencia

MIT.
