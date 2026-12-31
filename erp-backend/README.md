# Mini ERP (.NET 10 microservices, Clean Architecture, Keycloak, RabbitMQ)

## Run
    docker compose up --build

- API gateway: http://localhost:5000
- Keycloak console: http://localhost:8080 (admin / admin)
- RabbitMQ management: http://localhost:15672 (erp / erp)
- ERP test user: boss / boss123

Wait for Keycloak to finish starting, then run `requests.http` or the smoke test:

    powershell -NoProfile -ExecutionPolicy Bypass -File scripts/smoke-test.ps1

## Architecture

Microservices, each split into four Clean Architecture projects:

| Layer            | Contents                                                                | Depends on                  |
|------------------|-------------------------------------------------------------------------|-----------------------------|
| **Api**          | Controllers, DI composition root, messaging consumers                   | Application, Infrastructure |
| **Application**  | DTOs, mappers, services + service interfaces, repo/client interfaces    | Domain                      |
| **Domain**       | Entities, enums                                                         | nothing                     |
| **Infrastructure** | DbContext, repositories, EF migrations, HTTP/Keycloak clients, outbox | Application                 |

```
src/
├── Shared/                  cross-cutting: Keycloak JWT auth, service tokens, RabbitMQ core
├── Gateway/                 YARP reverse proxy (no domain logic, single project)
├── Clients/                 Clients.Domain / .Application / .Infrastructure / .Api
├── Stock/                   same four layers + stock movement consumer
├── Sales/                   same four layers + transactional outbox + result consumer
├── Purchases/               same four layers + transactional outbox + result consumer
└── Users/                   same four layers; Infrastructure = Keycloak Admin client (no DB)
```

Dependency rule: outer layers depend inward; Domain has no dependencies.
Repository **interfaces** live in Application, implementations in Infrastructure.

## Services
| Service   | Role                                  | Allowed roles           |
|-----------|---------------------------------------|-------------------------|
| Users     | Create/disable users (in Keycloak)    | admin                   |
| Clients   | Customer records                      | admin, sales            |
| Stock     | Products, quantities, movements       | read: any; write: admin, stock |
| Sales     | Draft, then confirm (stock goes down) | admin, sales            |
| Purchases | Draft, then receive (stock goes up)   | admin, purchasing       |

Each service with data has its own PostgreSQL database. Sales still calls Stock/Clients
over HTTP (with its Keycloak service account) to validate clients and fetch catalogue prices.

## Async stock movements (outbox + RabbitMQ)

Confirming a sale / receiving a purchase is eventually consistent:

1. `POST /api/sales/{id}/confirm` → **202 Accepted**, status `Confirming`.
   The status change and an outbox row commit in one DB transaction.
2. An outbox worker publishes the movement to RabbitMQ (at least once).
3. Stock consumes it, applies it atomically and idempotently (same reference = applied once),
   then publishes a result event. Poison messages go to a dead-letter queue.
4. Sales/Purchases consume the result: `Confirmed` / `Received`, or back to `Draft`
   when rejected (e.g. insufficient stock). Poll `GET /api/sales/{id}` to observe.

Re-confirming a confirmed sale returns 200 with the sale; retries and redelivery are safe.
The synchronous `POST /api/stock/movements` endpoint still exists (roles: internal, admin, stock).

## EF Core migrations

Migrations live in each service's Infrastructure (`Persistence/Migrations`) and are applied
at startup. To add a migration without a local .NET 10 SDK, use the SDK container:

    docker run --rm -v "%CD%":/work -w /work mcr.microsoft.com/dotnet/sdk:10.0 sh -c \
      "dotnet tool install -g dotnet-ef --version 10.0.* && export PATH=$PATH:/root/.dotnet/tools && \
       dotnet ef migrations add <Name> -p src/Stock/Stock.Infrastructure -s src/Stock/Stock.Api -o Persistence/Migrations"

## Before production
- HTTPS, real secrets, and no password grant (use Authorization Code + PKCE).
- Pagination, cancellations/returns, a suppliers table, automated tests.
- Outbox rows are kept after processing; add a cleanup job.

## Reset
    docker compose down -v
