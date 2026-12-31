# 2. Arquitetura em Camadas (Clean Architecture)

## Solução e projetos

A solução (`order-service.slnx`) tem 4 projetos .NET 8, organizados em **Clean Architecture** — as dependências sempre apontam "para dentro" (em direção ao Domain), nunca o contrário:

```
order-service/
├── order-service.slnx
├── order-service.Domain/          ← núcleo, zero dependências de outros projetos
├── order-service.Application/     ← depende de Domain
├── order-service.Infrastructure/  ← depende de Application + Domain
└── order-service.Api/             ← depende de Application + Infrastructure
```

## Grafo de dependências (via `ProjectReference` nos `.csproj`)

```mermaid
graph TD
    Api[order-service.Api] --> Application
    Api --> Infrastructure
    Infrastructure --> Application
    Infrastructure --> Domain
    Application --> Domain
```

- `order-service.Domain.csproj` → **nenhuma** referência de projeto. É o núcleo puro: entidades, Value Objects, interfaces de repositório, `Result<T>`.
- `order-service.Application.csproj` → referencia só `Domain`. Não conhece Dapper, Postgres, RabbitMQ nem ASP.NET — só usa `Microsoft.Extensions.Logging` como dependência externa.
- `order-service.Infrastructure.csproj` → referencia `Application` e `Domain`. É onde moram os detalhes técnicos: Dapper, Npgsql, RabbitMQ.Client, StackExchange.Redis, OpenTelemetry, Prometheus.
- `order-service.Api.csproj` (SDK `Microsoft.NET.Sdk.Web`) → referencia `Application` e `Infrastructure`. É a camada de entrada (host HTTP): controllers, middlewares, `Program.cs`, Swagger.

Essa regra de dependência é o que permite, por exemplo, trocar Dapper+Postgres por outro banco/ORM sem tocar em `Domain` ou `Application` — só a `Infrastructure` mudaria.

## Árvore de pastas completa

```
order-service.Domain/
├── Cliente/Domain/Entities/Cliente.cs
├── ItemPedido/Domain/Entities/ItemPedido.cs
├── OutboxMessages/Domain/Entities/OutboxMessage.cs
├── Pedidos/Domain/Entities/Pedido.cs
├── Repositories/
│   ├── ICacheRepository.cs
│   ├── IOutboxMessagesRepository.cs
│   └── IPedidoRepository.cs
├── Validation/DomainExceptionValidation.cs
├── ValueObjects/
│   ├── CPF.cs
│   ├── NomeCliente.cs
│   ├── NomeProduto.cs
│   ├── PrecoTotalPedido.cs
│   ├── QuantidadeItem.cs
│   └── ValorUnitarioItem.cs
├── Common/Result.cs
├── Events/          (reservado, ainda vazio)
└── Exceptions/       (reservado, ainda vazio)

order-service.Application/
├── DependencyInjection.cs
├── ItemPedido/DTOs/ItemRequest.cs
├── OutboxMessage/
│   ├── DTOs/OutboxMessageDTO.cs
│   └── UseCases/{DeleteOutBoxMessage, IDeleteOutBoxMessage}.cs
└── Pedido/
    ├── DTOs/{CriarPedidoRequest, PedidoCriadoEvent, PedidoDTO}.cs
    └── UseCases/
        ├── CriarPedidoUseCase.cs / ICriarPedidoUseCase.cs
        ├── BuscarPedidosUseCase.cs / IBuscarPedidosUseCase.cs
        ├── BuscarPedidosCacheUseCase.cs / IBuscarPedidosCacheUseCase.cs
        └── CacheUseCase.cs / ICacheUseCase.cs

order-service.Infrastructure/
├── Configuration/RabbitMqSettings.cs
├── DependencyInjection/
│   ├── InfrastructureServiceCollectionExtensions.cs
│   └── RabbitMqExtension.cs
├── MessageBroker/
│   ├── IMessagePublisher.cs
│   ├── OutboxPublisherWorker.cs
│   └── RabbitMqPublisher.cs
├── Persistence/
│   ├── Dtos/PedidoDto.cs
│   └── Repository/
│       ├── CacheRepository.cs
│       ├── OutboxMessagesRepository.cs
│       └── PedidoRepository.cs
└── Workers/OutboxCleanupBackgroundService.cs

order-service.Api/
├── Controllers/PedidoController.cs
├── Middleware/GlobalExceptionMiddleware.cs
├── Properties/launchSettings.json
├── Program.cs
├── appsettings.json
└── order-service.Api.http
```

## Convenção de namespaces por feature (dentro de cada camada)

Observe que dentro de `Domain` e `Application` as pastas são organizadas **por feature** (`Pedido/`, `ItemPedido/`, `OutboxMessage/`), e dentro de cada feature por tipo técnico (`DTOs/`, `UseCases/`, `Entities/`). É uma organização híbrida feature-first + technical-grouping, diferente de agrupar tudo por tipo técnico na raiz (`Controllers/`, `Services/`, `Repositories/` soltos). Isso facilita localizar tudo que pertence a "Pedido" e escala melhor quando o número de features cresce — útil de manter no SaaS conforme surgirem novos domínios (ex.: `Assinatura/`, `Fatura/`, `Tenant/`).
