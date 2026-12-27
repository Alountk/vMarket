# Referencia de endpoints

Rutas basadas en los controladores actuales. URL de desarrollo habitual: `http://localhost:5017/api`. Los endpoints protegidos requieren `Authorization: Bearer <jwt>`.

## Auth

| Método | Ruta | Acceso | Descripción |
| --- | --- | --- | --- |
| `POST` | `/Auth/login` | Público | Inicio de sesión; devuelve token y usuario |
| `POST` | `/Auth/google` | Público | Intercambio de credencial Google |
| `POST` | `/Auth/apple` | Público | Intercambio de credencial Apple |
| `POST` | `/Auth/register-email/send-code` | Público | Envía código de verificación |
| `POST` | `/Auth/register-email/confirm` | Público | Confirma código y marca email verificado |

El registro de usuario se realiza mediante `POST /Users`.

## Users

Todos los endpoints requieren autenticación excepto `POST /Users`. Las consultas y mutaciones por ID/email quedan limitadas al usuario del token. No hay un endpoint de listado de usuarios.

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/Users` | Crea una cuenta; devuelve `AuthResponseDto` (token y usuario) |
| `GET` | `/Users/{id}` | Obtiene usuario |
| `GET` | `/Users/email/{email}` | Busca por email |
| `PUT` | `/Users/{id}` | Actualiza perfil; devuelve usuario actualizado |
| `DELETE` | `/Users/{id}` | Elimina usuario |

## Videogames

Lecturas de catálogo son públicas. Las escrituras y el dashboard requieren autenticación. `POST /Videogames` requiere además email verificado. Solo el vendedor propietario puede actualizar o eliminar su anuncio.

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/Videogames` | Lista anuncios; admite `page` opcional y `pageSize` (por defecto 12) |
| `GET` | `/Videogames/{id}` | Obtiene anuncio |
| `GET` | `/Videogames/seller/my-items` | Anuncios del usuario autenticado; `page` y `pageSize` (por defecto 1 y 20) |
| `POST` | `/Videogames` | Crea anuncio; email verificado requerido |
| `PUT` | `/Videogames/{id}` | Actualiza anuncio |
| `DELETE` | `/Videogames/{id}` | Elimina anuncio |

## Chat

Los endpoints requieren autenticación. Iniciar una conversación también requiere email verificado. Solo comprador y vendedor pueden leer mensajes, entrar al grupo SignalR, enviar mensajes o marcarlos como leídos.

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/Chat/conversations/{videogameId}` | Inicia o recupera conversación para un anuncio |
| `GET` | `/Chat/conversations` | Lista conversaciones del usuario |
| `GET` | `/Chat/conversations/{conversationId}/messages` | Lista mensajes; el usuario debe participar |
| `POST` | `/Chat/conversations/{conversationId}/read` | Marca mensajes como leídos |

Hub SignalR: `/hubs/chat`. El hub requiere JWT; el cliente envía `access_token` en la query de conexión.

## Images

Subidas requieren autenticación. Lectura de imagen y metadatos son públicas.

| Método | Ruta | Descripción |
| --- | --- | --- |
| `POST` | `/Images/presigned-upload` | Solicita URL temporal de subida (JSON) |
| `POST` | `/Images/upload` | Subida multipart heredada; límite de 5 MiB |
| `POST` | `/Images/upload-minio` | Ruta multipart heredada; límite de 5 MiB |
| `GET` | `/Images/{fileName}` | Redirige a URL temporal de lectura |
| `GET` | `/Images/{fileName}/metadata` | Obtiene metadatos |

## Health

`GET /api/Health` expone el endpoint de salud de la API.
