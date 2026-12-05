# Edison

**English** · [Español](README.es.md)

Edison is a distributed system for pre-selling vehicle models. Sellers publish models with a price, stock, delivery date and image. Buyers reserve units, pay for them on a web portal, and get a PDF sale receipt. Seven .NET services and a Vue 3 web client communicate through a custom TCP protocol, gRPC, REST, WebSockets, webhooks and RabbitMQ events.

It was built as a **team project by three developers** (see [Team](#team)).

![CI](https://img.shields.io/badge/CI-GitHub_Actions-2088FF?logo=githubactions&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet&logoColor=white)
![Vue 3](https://img.shields.io/badge/Vue-3-4FC08D?logo=vuedotjs&logoColor=white)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-4-FF6600?logo=rabbitmq&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-8.4-4479A1?logo=mysql&logoColor=white)

> The domain language of the codebase is Spanish (class names, console UI and messages).

## Features

**Console client** (custom TCP protocol)
- Sign up and log in. Passwords are hashed with PBKDF2-SHA512 (600,000 iterations, random salt).
- Browse the catalog and filter by name, maximum price or availability.
- Create, edit and delete vehicle models. Upload and download each model's image in chunks.
- Request reservations. Each one stays *pending* for a configurable time and is then confirmed or rejected based on the stock left.
- List and cancel your own reservations, and download the PDF receipt.
- View your activity history from the audit log.

**Payments web portal** (Vue 3 + REST + WebSocket)
- Log in with the same account. The payments server checks credentials against the main server over gRPC and issues a JWT.
- Public catalog that updates live over a WebSocket fed by RabbitMQ events.
- Pay for confirmed reservations and track each payment's status. Approval is simulated: random, always approved or always rejected.

**Back-office console** (gRPC)
- Follow one model's sales statistics live through a gRPC server stream.
- Query overall statistics with date filters.

**Background services**
- Statistics: a read model built from domain events, stored in its own database.
- Receipts: generates a PDF for each sale with QuestPDF. It can also notify an external webhook in a generic or Discord format.

## Architecture

```mermaid
flowchart LR
    CLI[Console client] -- custom TCP protocol --> MAIN[Main server]
    WEB[Payments web portal<br/>Vue 3] -- REST + WebSocket --> PAY[Payments server<br/>ASP.NET Core]
    PAY -- gRPC --> MAIN
    MAIN -- gRPC --> PAY
    PAY -- webhook with shared secret --> MAIN
    ADMIN[Back-office console] -- gRPC streaming --> STATS[Statistics server]
    MAIN -- events --> MQ[(RabbitMQ<br/>topic exchange)]
    MQ --> PAY
    MQ --> STATS
    MQ --> REC[Receipts server]
    MAIN --> DB1[(MySQL edison)]
    PAY --> DB2[(MySQL edison_pagos)]
    STATS --> DB3[(MySQL edison_estadisticas)]
```

| Service | Project | Exposes |
|---|---|---|
| Main server | `Edison.Servidor` | TCP `8082` (custom protocol), gRPC `8083`, payments webhook `8084` |
| Payments server | `Edison.ServidorDePagos` | REST + WebSocket `8081`, internal gRPC `8086` |
| Statistics server | `Edison.ServidorDeEstadisticas` | gRPC `8085` |
| Receipts server | `Edison.ServidorDeComprobantes` | RabbitMQ consumer only |
| Payments web portal | `frontend/` | HTTP `8080` |
| Console client / back-office console | `Edison.Cliente` / `Edison.ClienteAdministrativo` | interactive terminal |

### Design decisions

- **Custom application protocol over raw sockets.** `Edison.Protocolo` defines request and response messages with a byte-level frame: header count, body length, and key/value headers. Large bodies such as images are split into numbered parts. The receiver checks the order and enforces a maximum block size, so a file never has to fit in memory as a single frame. `ILector`/`IEscritor` abstract the transport.
- **Layered solution.** Domain, repository interfaces, EF Core repositories, services, DTOs and serialization are separate projects. Each server only references what it needs: the receipts server, for example, depends only on `Comun` and `Mensajeria`.
- **Event-driven integration.** The main server publishes `modelo.*`, `reserva.*` and `venta.registrada` events to a durable topic exchange. Each consumer has its own durable queue bound by routing key, and there is a dead-letter exchange. Messages are acknowledged manually. A message that fails processing goes to the dead-letter queue, and one interrupted by a shutdown is requeued.
- **Database per service.** The main, payments and statistics servers each own a schema with their own EF Core migrations, applied on startup. Statistics are a read model fed only by events.
- **Synchronous calls where an answer is needed.** gRPC is used for authentication, catalog and reservation lookups between the payments and main servers, and for live statistics streaming.
- **Reliable payment notifications.** When a payment is credited, the payments server notifies the main server through a webhook. The webhook is authenticated with a shared secret compared in constant time (`CryptographicOperations.FixedTimeEquals`). A background service retries pending notifications periodically. Recording a sale is idempotent per payment, so a repeated notification does not create a second sale.
- **Concurrency.** Stock, reservations, users, images, payments and the audit log are each protected by a `SemaphoreSlim`. Pending reservations are scheduled in memory and rescheduled from the database after a restart.
- **12-factor configuration.** Everything is read from `EDISON_*` environment variables (see [`.env.example`](.env.example)).

## Tech stack

- **Backend:** C# / .NET 8, ASP.NET Core (REST, WebSockets, gRPC), Entity Framework Core with MySQL, RabbitMQ.Client 7, JWT Bearer, QuestPDF
- **Frontend:** Vue 3, TypeScript, Vite, Vue Router, VueUse, Pico CSS
- **Infrastructure:** Docker and Docker Compose, MySQL 8.4, RabbitMQ 4
- **Quality:** GitHub Actions, `dotnet format`, ESLint, Oxlint, Prettier, `vue-tsc`

## Repository structure

```text
.
├── backend/                    .NET 8 solution (Edison.sln)
│   ├── Edison.Servidor/                  main server: TCP protocol, gRPC, payments webhook
│   ├── Edison.ServidorDePagos/           payments REST API, WebSocket, JWT, gRPC
│   ├── Edison.ServidorDeEstadisticas/    statistics read model, gRPC streaming
│   ├── Edison.ServidorDeComprobantes/    PDF receipts, outbound webhook
│   ├── Edison.Cliente/                   console client
│   ├── Edison.ClienteAdministrativo/     back-office console
│   ├── Edison.Protocolo(.Interfaces)/    custom TCP protocol
│   ├── Edison.Contratos.Grpc/            .proto contracts
│   ├── Edison.Mensajeria/ · Edison.Eventos/   RabbitMQ topology, publisher, consumers, events
│   ├── Edison.Dominio(.Enums)/           domain model
│   ├── Edison.Servicios/                 application services
│   ├── Edison.Repositorios(.Interfaces)/ EF Core contexts, repositories, migrations
│   └── Edison.TransferenciaDeDatos.*/    DTOs and serialization
├── frontend/                   payments web portal (Vue 3 + Vite)
├── database/mysql-init/        MySQL init scripts (extra schemas and grants)
├── samples/postman/            Postman collection for the payments API and webhook
├── compose.yml                 runs the whole system
└── .github/workflows/ci.yml    build, lint and Docker image build
```

## Getting started

### With Docker (recommended)

Requirements: Docker with Compose v2.

```bash
cp .env.example .env
docker compose up -d --build
```

This starts MySQL, RabbitMQ and the main, payments, statistics and receipts servers, and serves the web portal at <http://localhost:8080>. The RabbitMQ management UI is at <http://localhost:15672>. Its user and password are in `.env`.

The two consoles are interactive, so run them in their own terminals:

```bash
docker compose run --rm cliente          # console client
docker compose run --rm cliente-admin    # back-office console
```

Generated images and PDF receipts are stored in `./datos/` on the host.

### Without Docker

Requirements: .NET 8 SDK, Node.js 22.18+ or 24.12+, and MySQL and RabbitMQ running locally, for example with `docker compose up -d db rabbitmq`.

```bash
# backend: each server reads its EDISON_* variables (see compose.yml for the full list)
cd backend
dotnet build Edison.sln
dotnet run --project Edison.Servidor

# frontend
cd frontend
cp .env.example .env.local
npm ci
npm run dev
```

## Test accounts

No accounts are seeded. Create one from the console client (**Crear Cuenta**). The same username and password work on the payments web portal.

To try the payment flow: create a model, reserve it, wait until the reservation is confirmed, then pay for it from the web portal. Set `EDISON_PAGOS_RESULTADO_SIMULACION` to `acreditado`, `rechazado` or `aleatorio` to control the simulated result.

## Tests

There is **no automated test suite** in this repository yet. Quality checks run in CI:

- `dotnet format whitespace --verify-no-changes` and `dotnet build -warnaserror` (zero warnings)
- `oxlint`, `eslint`, `prettier --check`, and `vue-tsc` type checking for the frontend
- `docker compose config` and a build of every Docker image

To test the payments REST API and the webhook by hand, use the Postman collection in [`samples/postman/`](samples/postman/). Its folders explain the order to run them in.

## Team

Built by a team of three developers:

| Name | GitHub |
|---|---|
| Santiago Sampo | [@SantiagoSampo](https://github.com/SantiagoSampo) |
| Lautaro Montes | [@lauta-r0](https://github.com/lauta-r0) |
| Agustín Guerequiz | [@AgustinGuerequiz](https://github.com/AgustinGuerequiz) |
