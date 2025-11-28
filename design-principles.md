# Design Principles and Patterns (Baseline)

- **Architecture**: Clean/hexagonal boundaries (API/CLI adapters ↔ Core domain ↔ Infrastructure). No domain → infrastructure references; dependency inversion everywhere.
- **SOLID + DRY**: Small, cohesive classes; interfaces for seams; avoid premature abstraction.
- **CQRS-lite**: Separate reads from commands where useful; keep simple flows simple.
- **Domain-driven shapes**: Clear aggregates/entities/value objects; domain services for business logic; shared DTOs only at edges.
- **Configuration**: Options pattern; environment-specific configs; no secrets in code; fail fast on missing config.
- **Composition**: Constructor injection; no service locators/singletons except stateless utilities.
- **Async by default**: Async I/O with cancellation; bounded concurrency for analysis workloads.
- **Resilience**: Timeouts, retries with backoff, circuit breakers where needed; graceful degradation to templates/offline paths.
- **Logging/observability**: Structured JSON logs, correlation IDs, minimal sensitive data; metrics/health checks for API, DB, Redis, RabbitMQ, queue depth.
- **Error handling**: Consistent error envelopes; don’t swallow exceptions; deterministic HTTP/exit codes.
- **Testing**: Unit tests on core/rules; integration tests with containerized Postgres/Redis/RabbitMQ; contract tests for adapters; perf smoke for 100k LOC.
- **Packaging/deployment**: Container-first, reproducible builds; pinned base images; non-root containers.
- **Privacy/offline AI**: No external model calls; sanitize inputs; audit metadata only; template fallback when AI unavailable.
- **Git/CI discipline**: Format/analysis gates; deterministic exits; avoid long-lived feature flags.
