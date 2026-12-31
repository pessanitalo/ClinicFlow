# ClinicFlow

Sistema de agendamento para clínicas (multi-tenant), com painel administrativo para a clínica
configurar serviços, horários de atendimento e contas de recebimento Pix. Ver contexto completo em
[Docs/requisitos-sistema-agendamento-clinicas.md](Docs/requisitos-sistema-agendamento-clinicas.md) e o
plano de implementação em [Docs/plano-implementacao-sistema-agendamento.md](Docs/plano-implementacao-sistema-agendamento.md).

## Status atual

Implementadas as **Fases 0, 1 e 2** do plano:

- **Fase 0** — solução .NET em Clean Architecture, EF Core + PostgreSQL, MudBlazor, CORS.
- **Fase 1** — entidades de domínio (`Clinica`, `Servico`, `ConfiguracaoAtendimento`, `ContaRecebimento`,
  `Cliente`, `Agendamento`, `Pagamento`), mapeamento explícito via Fluent API, migration inicial,
  repositórios, seed de dados de teste (2 clínicas fictícias) e testes unitários das regras de domínio
  mais críticas (geração de slots, troca de conta principal, isolamento entre clínicas, máquina de
  estados do agendamento).
- **Fase 2** — API + telas Blazor/MudBlazor para a clínica gerenciar serviços (com ativar/inativar),
  horários de atendimento por dia da semana e contas de recebimento Pix (com definição de conta
  principal). Ainda sem login real — a "clínica atual" é resolvida automaticamente como a primeira
  clínica cadastrada (ver `ClinicaContextFixo`), conforme previsto no plano até a implementação do
  login via Google (Fase 5).

As fases seguintes (motor de disponibilidade/agendamento do cliente, pagamento Pix, login Google +
Google Agenda, remarcação/histórico, qualidade/segurança, containerização) ainda não foram implementadas.

## Arquitetura da solução

Clean Architecture em 5 projetos (ver [Docs/02-arquitetura-em-camadas.md](Docs/02-arquitetura-em-camadas.md)
para o modelo de referência que foi seguido):

```
ClinicFlow.slnx
├── src/
│   ├── ClinicFlow.Domain/          ← núcleo: entidades, Value Objects, interfaces de repositório, Result<T>
│   ├── ClinicFlow.Application/     ← casos de uso, DTOs, validações (FluentValidation) — depende só de Domain
│   ├── ClinicFlow.Infrastructure/  ← EF Core, repositórios, DbContext, seed — depende de Application + Domain
│   ├── ClinicFlow.Api/             ← ASP.NET Core Web API (controllers, Program.cs, CORS)
│   └── ClinicFlow.Client/          ← Blazor WebAssembly + MudBlazor (painel da clínica)
└── tests/
    └── ClinicFlow.Domain.Tests/    ← testes unitários (xUnit + FluentAssertions) do Domain
```

Como é um sistema para poucos clientes (baixo volume), a solução é única (sem microsserviços) e não
usa Kafka, cache distribuído ou outras dependências de infraestrutura de escala — apenas PostgreSQL.

## Como rodar localmente

### Pré-requisitos
- .NET SDK 10
- Docker (para o PostgreSQL) — ou uma instância PostgreSQL local própria

### 1. Subir o banco de dados
```bash
docker compose up -d
```
Isso inicia um PostgreSQL em `localhost:5432` (usuário/senha/banco: `clinicflow`), conforme
[docker-compose.yml](docker-compose.yml).

Se preferir usar seu próprio PostgreSQL, ajuste a connection string em
`src/ClinicFlow.Api/appsettings.Development.json`.

### 2. Rodar a Api
```bash
dotnet run --project src/ClinicFlow.Api
```
Na primeira execução, a Api aplica as migrations pendentes e popula o banco com 2 clínicas fictícias
(`ClinicFlowDbSeeder`). A Api sobe em `https://localhost:7122` (dev).

### 3. Rodar o Client (Blazor)
```bash
dotnet run --project src/ClinicFlow.Client
```
Sobe em `https://localhost:7069` (dev). A URL da Api usada pelo Client está configurada em
`src/ClinicFlow.Client/wwwroot/appsettings.json` (`ApiBaseUrl`).

Na tela inicial há um botão **"Testar conexão"** que chama `GET /api/ping` na Api — útil para
confirmar rapidamente que Api, Client e CORS estão configurados corretamente.

### 4. Rodar os testes
```bash
dotnet test tests/ClinicFlow.Domain.Tests
```

## Comandos úteis de migration (EF Core)

```bash
dotnet tool install --global dotnet-ef   # uma vez, se ainda não tiver a ferramenta

dotnet ef migrations add NomeDaMigration \
  --project src/ClinicFlow.Infrastructure --startup-project src/ClinicFlow.Api \
  -o Persistence/Migrations

dotnet ef database update \
  --project src/ClinicFlow.Infrastructure --startup-project src/ClinicFlow.Api
```

> Nota: neste ambiente de desenvolvimento (sandbox), não havia Docker/PostgreSQL disponível para
> validar a aplicação da migration e o seed em um banco real — a migration foi gerada e revisada
> (mapeamento, tipos de coluna, índices e FKs conferem com o Fluent API), e toda a solução compila e os
> testes de domínio passam, mas a execução ponta a ponta com banco real ainda precisa ser validada no
> seu ambiente com `docker compose up -d` + `dotnet run`.
