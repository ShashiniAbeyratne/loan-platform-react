# Project Constitution

## Purpose
A loan application processing system that manages the full lifecycle of a loan application. It routes applications through risk scoring and document verification to reach an approval decision. Built as a portfolio/showcase project for resume and interviews.

## Users
Internal bank personnel who manage and process loan applications. They care about workflow clarity, decision auditability, and reliable application status tracking.

## Tech Stack
React (Vite + TypeScript + TailwindCSS + React Router + Zustand) + C# Microservice (.NET Aspire + YARP + MassTransit) + SQL Server + ASP.NET Core Identity + Duende IdentityServer

### Service architecture assignments
| Service | Architecture |
|---|---|
| LoanApplication | Clean Architecture |
| Risk Scoring | Clean Architecture |
| Notifications | Vertical Slice |
| DocumentManagement | Vertical Slice |

---

## Coding Standards

### From stack base constitution — React
- Strict TypeScript: no `any`, no implicit `any`, no `ts-ignore` without explanation
- Prefer `type` over `interface` unless declaration merging is needed
- All props explicitly typed
- Use `unknown` + Zod for untyped external data
- Components: PascalCase | Hooks: `use` prefix | Stores: `Store` suffix | Event handlers: `handle` prefix
- No business logic in page components — compose feature components only
- No direct `fetch`/`axios` in components — use Query hooks from `features/*/api/`
- Server state: TanStack Query | UI state: Zustand (no prop drilling beyond 2 levels) | Forms: React Hook Form + Zod
- No `useEffect` for data fetching
- TailwindCSS only — no inline `style={}` for layout; use `clsx`/`cn` for conditional classes
- Integration test per feature (component + MSW) | Unit tests for hooks + utils | No snapshot tests
- Test behaviour, not implementation
- All interactive elements keyboard accessible; form inputs must have labels; images must have `alt`

### From stack base constitution — C# Microservice
- C# 12 / .NET 8 minimum; nullable reference types enabled everywhere
- `record` types for commands, queries, events, DTOs
- File-scoped namespaces throughout
- Minimal API endpoints preferred over controllers in new services
- Services: `[Domain].Service` | Events: past tense `[Entity][Action]Event` | Consumers: `[EventName]Consumer`
- Domain events (MediatR, in-process) vs integration events (MassTransit, cross-service) — must never be confused
- Outbox pattern mandatory on every service that publishes integration events
- xUnit + FluentAssertions + NSubstitute + Testcontainers (real DB + real RabbitMQ in integration tests)
- Architecture tests (NetArchTest) for Clean Architecture services
- Contract tests for all shared message types
- `AddServiceDefaults()` in every service's `Program.cs`; OpenTelemetry traces mandatory
- Serilog structured logging — include `ServiceName`, `TraceId`, `UserId`
- Health checks at `/health` (liveness) and `/alive` (readiness) in every service
- RFC 7807 Problem Details for all error responses
- MassTransit consumers: retry + dead-letter queue; circuit breaker on all outbound HTTP (Polly)

### Project-specific overrides and additions
None — base constitutions apply as-is.

---

## Hard Constraints

### From stack base constitution — React
- No `useEffect` for data fetching — TanStack Query only
- No Redux — Zustand is the only approved state solution
- No class components — functional only
- No `.env` commits — use `.env.example`; `VITE_` prefix on all client env vars

### From stack base constitution — C# Microservice
- No shared database between services — ever
- No direct project references across service projects — shared contracts only
- No synchronous HTTP for cross-service commands — MassTransit events only
- Outbox pattern on all event-publishing services — no exceptions
- No `Console.WriteLine` — structured logging only
- No hardcoded connection strings or URLs — all via Aspire / environment config
- OpenTelemetry cannot be disabled

### Project-specific constraints
- **Free tier only** — no paid services anywhere in the stack (hosting, database, auth, messaging, monitoring). Every infrastructure choice must fit within the free tier of its provider.
- Design with free-tier resource limits in mind: expect cold starts on hosted services, limited memory/CPU, and storage caps. Do not assume always-on behaviour.

---

## Human Approval Required For

### From stack base constitution — React
- Adding a new third-party library (discuss alternatives first)
- Introducing a new global provider or context
- Changing the folder structure convention
- Any change to the Vite config or build pipeline

### From stack base constitution — C# Microservice
- Adding a new service
- Adding a new message contract (affects multiple services)
- Changing an existing event schema (breaking change — requires versioning strategy)
- Introducing a new external dependency (third-party API, new infrastructure)
- Schema migrations on any service database
- Changing YARP routing rules (affects all clients)

### Project-specific approval gates
- Any change to defined scope or requirements — must be approved before work begins
- Before committing any changes

---

## Non-Functional Targets

### Frontend
- Lighthouse performance score ≥ 90
- Single JS chunk ≤ 250KB uncompressed
- All async operations show loading and error states — no silent failures

### Backend
- P99 read endpoints < 300ms per service
- P99 command endpoints < 1s per service
- Retry policy: 3× exponential backoff, then dead-letter queue
- RabbitMQ queues durable — messages survive broker restart
- Graceful shutdown: respect `CancellationToken` everywhere
- All service endpoints require auth unless explicitly documented as public

---

## Last Updated
2026-06-12

## Stack base constitutions applied
- `templates/constitutions/react.md`
- `templates/constitutions/csharp-microservice.md`
