# Edison

[English](README.md) · **Español**

Edison es un sistema distribuido para la preventa de modelos de vehículos. Los vendedores publican modelos con precio, stock, fecha de entrega e imagen. Los compradores reservan unidades, las pagan en un portal web y reciben un comprobante de venta en PDF. Siete servicios .NET y un cliente web en Vue 3 se comunican mediante un protocolo TCP propio, gRPC, REST, WebSockets, webhooks y eventos de RabbitMQ.

Lo desarrollamos **en equipo, entre tres desarrolladores** (ver [Equipo](#equipo)).

![CI](https://img.shields.io/badge/CI-GitHub_Actions-2088FF?logo=githubactions&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![Vue 3](https://img.shields.io/badge/Vue-3-4FC08D?logo=vuedotjs&logoColor=white)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-4-FF6600?logo=rabbitmq&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-8.4-4479A1?logo=mysql&logoColor=white)

## Funcionalidades

**Cliente de consola** (protocolo TCP propio)
- Registro e inicio de sesión. Las contraseñas se guardan con PBKDF2-SHA512 (600.000 iteraciones y sal aleatoria).
- Catálogo con filtros por nombre, precio máximo y disponibilidad.
- Alta, modificación y baja de modelos de vehículos. La imagen de cada modelo se sube y se descarga en partes.
- Solicitud de reservas. Cada una queda *pendiente* durante un tiempo configurable y después se confirma o se rechaza según el stock disponible.
- Consulta y cancelación de las reservas propias, y descarga del comprobante en PDF.
- Historial de actividad a partir del registro de auditoría.

**Portal web de pagos** (Vue 3 + REST + WebSocket)
- Inicio de sesión con la misma cuenta. El servidor de pagos valida las credenciales contra el servidor principal por gRPC y emite un JWT.
- Catálogo público que se actualiza en vivo por WebSocket, alimentado con eventos de RabbitMQ.
- Pago de reservas confirmadas y seguimiento del estado de cada pago. La acreditación es simulada: aleatoria, siempre aprobada o siempre rechazada.

**Consola de administración** (gRPC)
- Seguimiento en vivo de las estadísticas de venta de un modelo mediante un stream de gRPC.
- Estadísticas generales con filtro por fechas.

**Servicios en segundo plano**
- Estadísticas: un modelo de lectura construido a partir de eventos de dominio, con su propia base de datos.
- Comprobantes: genera un PDF por cada venta con QuestPDF. También puede avisar a un webhook externo con formato genérico o de Discord.

## Arquitectura

```mermaid
flowchart LR
    CLI[Cliente de consola] -- protocolo TCP propio --> MAIN[Servidor principal]
    WEB[Portal web de pagos<br/>Vue 3] -- REST + WebSocket --> PAY[Servidor de pagos<br/>ASP.NET Core]
    PAY -- gRPC --> MAIN
    MAIN -- gRPC --> PAY
    PAY -- webhook con secreto compartido --> MAIN
    ADMIN[Consola de administración] -- streaming gRPC --> STATS[Servidor de estadísticas]
    MAIN -- eventos --> MQ[(RabbitMQ<br/>exchange topic)]
    MQ --> PAY
    MQ --> STATS
    MQ --> REC[Servidor de comprobantes]
    MAIN --> DB1[(MySQL edison)]
    PAY --> DB2[(MySQL edison_pagos)]
    STATS --> DB3[(MySQL edison_estadisticas)]
```

| Servicio | Proyecto | Expone |
|---|---|---|
| Servidor principal | `Edison.Servidor` | TCP `8082` (protocolo propio), gRPC `8083`, webhook de pagos `8084` |
| Servidor de pagos | `Edison.ServidorDePagos` | REST + WebSocket `8081`, gRPC interno `8086` |
| Servidor de estadísticas | `Edison.ServidorDeEstadisticas` | gRPC `8085` |
| Servidor de comprobantes | `Edison.ServidorDeComprobantes` | solo consume de RabbitMQ |
| Portal web de pagos | `frontend/` | HTTP `8080` |
| Cliente de consola / consola de administración | `Edison.Cliente` / `Edison.ClienteAdministrativo` | terminal interactiva |

### Decisiones de diseño

- **Protocolo de aplicación propio sobre sockets.** `Edison.Protocolo` define los mensajes de solicitud y respuesta con una trama a nivel de bytes: cantidad de encabezados, largo del cuerpo y encabezados clave/valor. Los cuerpos grandes, como las imágenes, se dividen en partes numeradas. El receptor valida el orden y un tamaño máximo por bloque, así un archivo nunca tiene que entrar en memoria como una sola trama. `ILector`/`IEscritor` abstraen el transporte.
- **Solución por capas.** Dominio, interfaces de repositorios, repositorios con EF Core, servicios, DTO y serialización son proyectos separados. Cada servidor referencia solo lo que necesita: por ejemplo, el de comprobantes depende únicamente de `Comun` y `Mensajeria`.
- **Integración por eventos.** El servidor principal publica eventos `modelo.*`, `reserva.*` y `venta.registrada` en un exchange topic durable. Cada consumidor tiene su propia cola durable, vinculada por clave de ruteo, y hay un exchange de mensajes muertos. La confirmación de mensajes es manual. Un mensaje que falla al procesarse va a la cola de muertos, y uno interrumpido por un apagado se reencola.
- **Una base de datos por servicio.** Los servidores principal, de pagos y de estadísticas tienen cada uno su esquema y sus migraciones de EF Core, que se aplican al arrancar. Las estadísticas son un modelo de lectura que se alimenta solo de eventos.
- **Llamadas sincrónicas donde hace falta una respuesta.** Se usa gRPC para la autenticación y las consultas de catálogo y reservas entre los servidores de pagos y principal, y para transmitir las estadísticas en vivo.
- **Notificaciones de pago confiables.** Cuando se acredita un pago, el servidor de pagos avisa al principal mediante un webhook. El webhook se autentica con un secreto compartido que se compara en tiempo constante (`CryptographicOperations.FixedTimeEquals`). Un servicio en segundo plano reintenta periódicamente las notificaciones pendientes. El registro de la venta es idempotente por pago, así que una notificación repetida no crea una segunda venta.
- **Concurrencia.** El stock, las reservas, los usuarios, las imágenes, los pagos y la auditoría están protegidos cada uno con un `SemaphoreSlim`. Las reservas pendientes se programan en memoria y se reprograman desde la base al reiniciar.
- **Configuración 12-factor.** Todo se lee de variables de entorno `EDISON_*` (ver [`.env.example`](.env.example)).

## Tecnologías

- **Backend:** C# / .NET 8, ASP.NET Core (REST, WebSockets, gRPC), Entity Framework Core con MySQL, RabbitMQ.Client 7, JWT Bearer, QuestPDF
- **Frontend:** Vue 3, TypeScript, Vite, Vue Router, VueUse, Pico CSS
- **Infraestructura:** Docker y Docker Compose, MySQL 8.4, RabbitMQ 4
- **Calidad:** GitHub Actions, `dotnet format`, ESLint, Oxlint, Prettier, `vue-tsc`

## Estructura del repositorio

```text
.
├── backend/                    solución .NET 8 (Edison.sln)
│   ├── Edison.Servidor/                  servidor principal: protocolo TCP, gRPC, webhook de pagos
│   ├── Edison.ServidorDePagos/           API REST de pagos, WebSocket, JWT, gRPC
│   ├── Edison.ServidorDeEstadisticas/    modelo de lectura de estadísticas, streaming gRPC
│   ├── Edison.ServidorDeComprobantes/    comprobantes PDF, webhook saliente
│   ├── Edison.Cliente/                   cliente de consola
│   ├── Edison.ClienteAdministrativo/     consola de administración
│   ├── Edison.Protocolo(.Interfaces)/    protocolo TCP propio
│   ├── Edison.Contratos.Grpc/            contratos .proto
│   ├── Edison.Mensajeria/ · Edison.Eventos/   topología de RabbitMQ, publicador, consumidores y eventos
│   ├── Edison.Dominio(.Enums)/           modelo de dominio
│   ├── Edison.Servicios/                 servicios de aplicación
│   ├── Edison.Repositorios(.Interfaces)/ contextos de EF Core, repositorios y migraciones
│   └── Edison.TransferenciaDeDatos.*/    DTO y serialización
├── frontend/                   portal web de pagos (Vue 3 + Vite)
├── database/mysql-init/        scripts de inicialización de MySQL (esquemas extra y permisos)
├── samples/postman/            colección de Postman para la API de pagos y el webhook
├── compose.yml                 levanta todo el sistema
└── .github/workflows/ci.yml    compilación, lint y build de imágenes Docker
```

## Cómo levantarlo

### Con Docker (recomendado)

Requisitos: Docker con Compose v2.

```bash
cp .env.example .env
docker compose up -d --build
```

Esto levanta MySQL, RabbitMQ y los servidores principal, de pagos, de estadísticas y de comprobantes. El portal web queda en <http://localhost:8080> y el panel de RabbitMQ en <http://localhost:15672>. El usuario y la contraseña del panel están en `.env`.

Las dos consolas son interactivas, así que se ejecutan en su propia terminal:

```bash
docker compose run --rm cliente          # cliente de consola
docker compose run --rm cliente-admin    # consola de administración
```

Las imágenes y los comprobantes PDF generados se guardan en `./datos/` en el host.

### Sin Docker

Requisitos: SDK de .NET 8, Node.js 22.18+ o 24.12+, y MySQL y RabbitMQ corriendo en local, por ejemplo con `docker compose up -d db rabbitmq`.

```bash
# backend: cada servidor lee sus variables EDISON_* (la lista completa está en compose.yml)
cd backend
dotnet build Edison.sln
dotnet run --project Edison.Servidor

# frontend
cd frontend
cp .env.example .env.local
npm ci
npm run dev
```

## Cuentas de prueba

No hay cuentas precargadas. Creá una desde el cliente de consola (**Crear Cuenta**). El mismo usuario y la misma contraseña sirven en el portal web de pagos.

Para probar el flujo de pago: creá un modelo, reservalo, esperá a que la reserva se confirme y pagala desde el portal web. Con `EDISON_PAGOS_RESULTADO_SIMULACION` (`acreditado`, `rechazado` o `aleatorio`) elegís el resultado simulado.

## Tests

El repositorio **todavía no tiene una suite de tests automatizados**. En CI se ejecutan estos controles de calidad:

- `dotnet format whitespace --verify-no-changes` y `dotnet build -warnaserror` (sin advertencias)
- `oxlint`, `eslint`, `prettier --check` y verificación de tipos con `vue-tsc` en el frontend
- `docker compose config` y el build de todas las imágenes Docker

Para probar a mano la API REST de pagos y el webhook, usá la colección de Postman de [`samples/postman/`](samples/postman/). Sus carpetas explican en qué orden ejecutarlas.

## Equipo

Proyecto desarrollado por un equipo de tres desarrolladores:

| Nombre | GitHub |
|---|---|
| Santiago Sampo | [@SantiagoSampo](https://github.com/SantiagoSampo) |
| Lautaro Montes | [@lauta-r0](https://github.com/lauta-r0) |
| Agustín Guerequiz | [@AgustinGuerequiz](https://github.com/AgustinGuerequiz) |
