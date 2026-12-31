# Plano de Implementação — Sistema de Agendamento para Clínicas

> Baseado no documento de requisitos já definido. Este plano organiza o desenvolvimento em fases incrementais, priorizando ter algo funcional o quanto antes (agenda + agendamento) antes de plugar pagamento e integrações externas — assim você testa a lógica principal sem depender de contas ainda não configuradas no ASAAS/Mercado Pago/Google.

> 🧭 **Nota sobre o modelo de implementação (Claude Haiku):** este plano foi detalhado com o máximo de especificidade possível (nomes de tabelas, colunas, tipos, constraints, enums e regras exatas) justamente para reduzir a necessidade de decisões ambíguas durante a implementação. Ao pedir para o Haiku implementar cada tarefa, cole também o trecho relevante deste documento (e do Anexo A, quando envolver dados) na instrução — modelos menores tendem a "preencher lacunas" com suposições razoáveis, mas nem sempre iguais às suas; quanto mais explícito o pedido, mais consistente o resultado. Peça uma tarefa/entidade por vez (ex.: "implemente a entidade `Servico` conforme o Anexo A, seção 2.2"), em vez de "implemente a Fase 1 inteira" de uma vez.

---

## Fase 0 — Preparação e Setup do Ambiente

**Objetivo:** ter o esqueleto do projeto rodando localmente.

- Criar solução .NET com os projetos:
  - `Api` (.NET Core 10 — Web API)
  - `Client` (Blazor WebAssembly + MudBlazor)
  - `Domain` (entidades, regras de negócio, interfaces)
  - `Infrastructure` (EF Core, repositórios, integrações externas — Google, ASAAS, Mercado Pago)
  - `Shared`/`Contracts` (DTOs usados entre Client e Api)
- Configurar PostgreSQL local (Docker apenas para o banco, se quiser, sem containerizar a app ainda).
- Configurar EF Core + primeira Migration vazia para validar a conexão com o banco.
- Configurar MudBlazor no projeto Client (tema, layout base).
- Configurar CORS entre Api e Client.
- Definir estrutura de pastas seguindo Clean Architecture (Domain → Application → Infrastructure → Api/Client).

**Entregável:** projeto compilando, Blazor consumindo um endpoint de teste da Api, banco conectado.

---

## Fase 1 — Modelagem de Dados e Domínio Central

**Objetivo:** ter as entidades principais mapeadas e persistidas, sem telas ainda.

> 📎 **O desenho completo das tabelas (colunas, tipos, constraints, índices, enums e a decisão sobre o relacionamento Clínica x Cliente) está no [Anexo A](#anexo-a--modelo-de-dados-detalhado), ao final deste documento.** Use o Anexo A como fonte da verdade ao pedir para o Haiku gerar as classes de entidade e o `Fluent API` de cada uma — ele já está no nível de detalhe necessário para implementação direta, sem precisar inferir tipos ou tamanhos de coluna.

### Entidades principais (visão resumida — ver Anexo A para o detalhe completo)
- `Clinica` (dados cadastrais)
- `Servico` (nome, descrição, valor, duração, ativo/inativo, ClinicaId)
- `ConfiguracaoAtendimento` (dias da semana, hora início/fim, duração do slot, ClinicaId)
- `ContaRecebimento` (chave Pix/dados, provedor, principal, ativo/inativo, ClinicaId)
- `Cliente` (dados de contato, vinculado à conta Google **e a uma única Clínica** — ver justificativa no Anexo A)
- `Agendamento` (ClienteId, ServicoId, Data/Hora, Status, ClinicaId)
- `Pagamento` (AgendamentoId, Provedor usado, Status, valor, QrCode, referência externa)

### Tarefas
- Mapear cada entidade explicitamente via Fluent API (tamanhos de coluna, tipos, índices, chaves estrangeiras) conforme especificado no Anexo A — nada de `MaxLength` implícito.
- Criar a migration inicial com **todas** as tabelas do Anexo A de uma vez (evita retrabalho de migrations incrementais nesta fase inicial) e aplicar no banco.
- Criar o **índice único parcial** de disponibilidade de horário (RN02) já nesta fase — ver Anexo A, seção 4. Não deixar para a Fase 3/4: é constraint de banco, faz parte do schema.
- Implementar repositórios/serviços de domínio básicos (CRUD interno, sem exposição via API ainda).
- Escrever testes unitários das regras de domínio mais críticas (ex.: cálculo de slots disponíveis, isolamento entre clínicas, violação do índice único simulando dois agendamentos concorrentes no mesmo horário).

**Entregável:** banco de dados completo com todas as tabelas e constraints do Anexo A, seed de dados de teste (1-2 clínicas fictícias, 2-3 clientes vinculados a cada uma).

---

## Fase 2 — Gestão de Clínica (Back-office)

**Objetivo:** a clínica já consegue configurar tudo que precisa, via API + telas Blazor.

- API: endpoints de CRUD para `Servico`, `ConfiguracaoAtendimento`, `ContaRecebimento`.
- Regra de ativar/inativar serviço (soft status, não exclusão).
- Regra de conta principal entre múltiplas contas de recebimento.
- Telas Blazor (MudBlazor) para o painel da clínica:
  - Lista/cadastro/edição de serviços com botão de ativar/inativar
  - Configuração de horários de atendimento (dias, intervalo, duração do slot)
  - Cadastro de contas de recebimento (com definição de principal)
- Validações de entrada (FluentValidation ou Data Annotations, a definir).

**Entregável:** uma clínica consegue configurar completamente seus serviços, horários e contas pelo painel — ainda sem login real (pode usar um usuário fixo/mock por enquanto).

---

## Fase 3 — Motor de Disponibilidade e Fluxo de Agendamento (sem pagamento ainda)

**Objetivo:** o cliente consegue navegar, escolher serviço/horário e "reservar" (sem pagar ainda), com a garantia de que dois clientes nunca conseguem reservar o mesmo horário.

### Máquina de estados do `Agendamento` (definir explicitamente antes de codar)
Status possíveis (ver enum completo no Anexo A, seção 3): `Pendente`, `Confirmado`, `Expirado`, `Remarcado`.

Transições permitidas:
- `Pendente → Confirmado` (pagamento aprovado — Fase 4)
- `Pendente → Expirado` (prazo de pagamento estourou — job de expiração)
- `Confirmado → Remarcado` (Fase 6 — cria um novo `Agendamento` com o mesmo `PagamentoId`, e marca o antigo como `Remarcado`; **não existe update in-place da data**, para preservar histórico)

Transições **não permitidas** (bloquear explicitamente no código, não só por omissão):
- `Confirmado → Cancelado` (não existe esse status — RN06)
- `Confirmado → Expirado`
- Qualquer transição a partir de `Expirado` ou `Remarcado`

### Garantia de não haver dois agendamentos no mesmo horário (RN02)
Esta é a regra mais crítica do sistema. A solução é **no nível de banco de dados**, não apenas na aplicação:

1. Criar o índice único parcial descrito no Anexo A (seção 4) sobre `(ClinicaId, DataHoraInicio)` filtrado por `Status IN ('Pendente', 'Confirmado')`.
2. O fluxo de reserva deve ser: **verificar disponibilidade na tela (consulta simples, só para UX) → tentar o `INSERT` do `Agendamento` com status `Pendente` diretamente → se o banco rejeitar por violação do índice único, capturar a exceção e retornar "horário indisponível, escolha outro"** para o cliente, atualizando a lista de horários livres na tela.
3. Não usar lock manual em memória, `lock` do C#, cache ou verificação-depois-inserção sem constraint — nenhuma dessas abordagens é segura com mais de uma requisição simultânea ou mais de uma instância da API rodando.
4. No botão de "reservar" no Blazor, desabilitar o botão imediatamente após o clique (evita duplo clique gerando duas tentativas de `INSERT` do mesmo cliente, embora a constraint já impeça duplicidade real).

### Job de expiração de horários pendentes
- Implementar como `BackgroundService` (.NET) rodando em intervalo curto (ex.: a cada 1 minuto).
- Query: todo `Agendamento` com `Status = Pendente` e `CriadoEm + TempoLimiteMinutos < DataHoraAtual` → atualizar para `Status = Expirado`.
- `TempoLimiteMinutos` deve ser configurável via `appsettings` (não hardcoded), valor padrão sugerido: 15 minutos (RF17).
- A operação de expirar é idempotente (rodar duas vezes no mesmo registro não causa problema) — não é necessário lock distribuído nesta fase, mesmo que no futuro existam múltiplas instâncias da API.

### Geração de slots disponíveis
- Serviço de geração de slots com base na `ConfiguracaoAtendimento` (considerando duração do serviço, se aplicável — ver RF09).
- O cálculo deve excluir automaticamente: horários já com `Agendamento` em `Pendente` ou `Confirmado`, intervalos de pausa/feriados/bloqueios (se configurados), e horários no passado.
- Retornar ao front apenas os slots efetivamente livres — a validação final continua sendo o `INSERT` + constraint (item acima), a geração de slots é só para exibição/UX.

### Telas Blazor do lado do cliente
- Seleção de serviço (lista de serviços ativos daquela clínica, já que o paciente acessa uma única clínica — ver requisitos atualizados)
- Calendário com horários disponíveis
- Tela de "aguardando pagamento" (mockada por enquanto — vira real na Fase 4)
- Mensagem de erro clara e específica quando o horário escolhido acabou de ser ocupado por outro cliente (retry automático sugerindo o próximo horário livre é um bom toque de UX, mas não obrigatório nesta fase)

**Entregável:** fluxo completo de seleção e reserva temporária de horário, com a garantia de unicidade validada por teste (dois requests simultâneos para o mesmo slot — só um deve ter sucesso), sem integração de pagamento real ainda (pode simular confirmação manual via endpoint de teste).

---

## Fase 4 — Integração de Pagamento via Pix (ASAAS + Mercado Pago)

**Objetivo:** substituir a simulação por pagamento real via Pix, com redundância entre provedores.

> ⚠️ Pré-requisito: você precisa ter conta criada (mesmo que sandbox) no ASAAS e no Mercado Pago antes desta fase.

> 🔀 **Estratégia de failover assumida (a confirmar com você antes de implementar):** para manter a v1 simples, o sistema usa sempre o provedor marcado como `Principal` em `ContaRecebimento` (ver Anexo A). Se ele ficar indisponível, a troca para o backup é feita **alterando a configuração no painel da clínica** (marcar o outro como principal), e o sistema passa a usar o novo principal automaticamente a partir da próxima cobrança gerada — sem precisar de deploy. O failover **automático dentro da mesma requisição** (tentar A, se falhar tentar B na hora) fica como evolução da Fase 7, já que exige tratar timeout, retry e idempotência de cobrança duplicada com mais cuidado. Se você preferir o failover automático já nesta fase, é só avisar que ajusto o plano.

- Criar a interface `IPixPaymentProvider` no `Domain`/`Application`:
  ```csharp
  public interface IPixPaymentProvider
  {
      string ProviderName { get; } // "ASAAS" ou "MercadoPago"
      Task<PixChargeResult> CriarCobrancaAsync(PixChargeRequest request, CancellationToken ct);
      Task<PixStatusResult> ConsultarStatusAsync(string referenciaExterna, CancellationToken ct);
      bool ValidarAssinaturaWebhook(HttpRequest request, string payload);
  }
  ```
  com implementações `AsaasPaymentProvider` e `MercadoPagoPaymentProvider` na `Infrastructure`, ambas usando `HttpClient` puro via `HttpClientFactory` (um `HttpClient` nomeado por provedor, com `BaseAddress` e headers de autenticação configurados no `Program.cs`).
- Implementar geração de cobrança Pix + QR Code em cada provedor, mapeando a resposta de cada API para o mesmo `PixChargeResult` (payload/copia-e-cola do Pix, imagem/base64 do QR Code, referência externa, data de expiração).
- Resolver, na hora de criar a cobrança, qual provedor usar consultando `ContaRecebimento` da clínica (`Principal = true` e `Ativo = true`). Registrar o nome do provedor efetivamente usado no campo `Pagamento.Provedor`.
- Implementar recebimento de confirmação:
  - Webhook (endpoint dedicado por provedor, ex.: `/webhooks/asaas` e `/webhooks/mercadopago`) — validar autenticidade da notificação conforme a documentação de cada provedor (`ValidarAssinaturaWebhook`) antes de processar qualquer dado do payload.
  - Fallback de consulta ativa (polling via `ConsultarStatusAsync`, num `BackgroundService` separado do de expiração) para cobranças pendentes há mais de X minutos, caso o webhook falhe ou não esteja configurado ainda em ambiente de dev.
- Ao confirmar pagamento:
  - Atualizar `Pagamento.Status` para `Confirmado` e `Agendamento.Status` para `Confirmado`, numa única transação.
  - Disparar criação do evento no Google Agenda (Fase 5) — de forma assíncrona/desacoplada (ex.: fila interna simples ou apenas `try/catch` isolado), para que uma falha no Google Agenda **não** reverta a confirmação do pagamento/agendamento.
- Implementar (bloquear por design, não só por ausência de botão) a regra de **não permitir cancelamento pós-pagamento** e **não haver reembolso** — retornar erro explícito (ex.: `409 Conflict` com mensagem clara) se alguém tentar chamar esses endpoints diretamente na API.
- Garantir que nenhuma opção de cartão de crédito seja exposta em nenhuma tela/endpoint (RN08) — inclusive validar que os provedores não retornem, por padrão, outras formas de pagamento nos payloads de cobrança.

**Entregável:** cliente paga via Pix de verdade (sandbox), sistema confirma automaticamente e atualiza o agendamento, com o provedor usado registrado para auditoria.

---

## Fase 5 — Integração com Google (Login + Google Agenda)

**Objetivo:** login via Google funcionando e sincronização real com Google Agenda.

> ⚠️ Pré-requisito: projeto criado no Google Cloud Console com Client ID/Secret, APIs habilitadas (Calendar API + OAuth consent screen configurado).

- Implementar autenticação OAuth 2.0 / OpenID Connect com Google no Blazor WASM + Api (ex.: `Microsoft.AspNetCore.Authentication.Google` no back-end emitindo token/cookie ou JWT para o front).
- Vincular login do cliente e da clínica à conta Google autenticada.
- Implementar conexão da clínica com sua própria Google Agenda (fluxo de autorização separado, com escopo de Calendar).
- Implementar criação automática de evento na agenda ao confirmar pagamento.
- Implementar verificação de conflito consultando eventos existentes na agenda antes de liberar um slot como disponível.
- Implementar atualização/remoção do evento em caso de remarcação.

**Entregável:** login funcional via Google, agenda sincronizada nos dois sentidos (sistema → Google e Google → disponibilidade).

---

## Fase 6 — Remarcação, Histórico e Painéis Finais

**Objetivo:** completar as funcionalidades de gestão e visualização.

- Implementar fluxo de remarcação (libera slot antigo, ocupa novo, atualiza Google Agenda, sem nova cobrança).
- Painel do cliente: histórico de agendamentos, status de pagamento, opção de remarcar.
- Painel da clínica: agenda visual (dia/semana), histórico de agendamentos e pagamentos, filtros básicos.
- Notificações (definir canal — e-mail como ponto de partida mais simples).

**Entregável:** sistema funcionalmente completo de ponta a ponta.

---

## Fase 7 — Qualidade, Segurança e Auditoria

**Objetivo:** consolidar boas práticas antes de ir para produção.

- Revisão de Clean Code/SOLID em todos os serviços críticos (evitar duplicação entre os dois providers de pagamento, por exemplo, usando uma interface comum bem definida).
- Logs estruturados (ex.: Serilog) para transações de pagamento e alterações de agendamento.
- Tratamento de erros e resiliência (Polly pode ser avaliado só para retry/circuit breaker de HTTP, não para os SDKs de pagamento — a definir se você quer manter isso 100% sem libs também).
- Testes de integração dos fluxos críticos (agendamento + pagamento + Google Agenda).
- Revisão de conformidade com LGPD (dados de clientes, retenção, etc.).

**Entregável:** sistema estável, testado e pronto para deploy.

---

## Fase 8 — Containerização (Futuro)

**Objetivo:** empacotar a aplicação para deploy simplificado.

- Dockerfile para a Api.
- Dockerfile para o Client (ou servir estático via a própria Api).
- `docker-compose` incluindo Api, Client e PostgreSQL.
- Externalizar configurações sensíveis via variáveis de ambiente.

**Entregável:** `docker-compose up` sobe o ambiente completo.

---

## Resumo — Ordem Recomendada

| Fase | Foco | Depende de configuração externa? |
|---|---|---|
| 0 | Setup do projeto | Não |
| 1 | Modelagem de dados | Não |
| 2 | Painel da clínica | Não |
| 3 | Fluxo de agendamento (sem pagamento) | Não |
| 4 | Pagamento Pix (ASAAS + Mercado Pago) | **Sim** — contas sandbox |
| 5 | Login Google + Google Agenda | **Sim** — Google Cloud Console |
| 6 | Remarcação e painéis finais | Não |
| 7 | Qualidade e segurança | Não |
| 8 | Containerização | Não |

**Sugestão prática:** enquanto você não cria as contas do ASAAS, Mercado Pago e do projeto no Google Cloud, dá pra avançar tranquilamente até o fim da Fase 3 — que já é a parte mais trabalhosa em termos de lógica de negócio (disponibilidade, slots, bloqueio temporário). Isso rende bastante progresso sem travar em nenhuma dependência externa.

---

---

## Anexo A — Modelo de Dados Detalhado

> Este anexo é a fonte da verdade para a Fase 1. Todos os tipos são pensados para **PostgreSQL** e mapeamento **explícito** via Fluent API (RNF05) — nenhum campo de texto deve ficar sem tamanho definido.

### A.1 Decisão: relacionamento Clínica x Cliente

**Pergunta que estava em aberto:** quando a mesma pessoa (mesma conta Google) usa o sistema em duas clínicas diferentes, ela deve ser **um único cadastro global** (reaproveitado entre clínicas) ou **um cadastro isolado por clínica**?

**Decisão adotada neste plano: cadastro isolado por clínica.** Ou seja, `Cliente` pertence a **exatamente uma** `Clinica` (chave estrangeira `ClinicaId` obrigatória, não anulável). Se a mesma pessoa (mesmo `GoogleSub`) agendar em duas clínicas diferentes, ela terá **dois registros de `Cliente`** distintos — um por clínica.

**Por que essa opção, e não um cadastro global compartilhado:**
- Reflete diretamente o requisito de que o paciente só enxerga uma clínica por vez (RN05) — o modelo de dados já "fala a mesma língua" da regra de negócio, sem precisar de tabela de vínculo extra (`ClinicaPaciente`) nem de lógica adicional para descobrir "qual contato usar em qual clínica".
- Simplifica todas as consultas e o isolamento multi-tenant: `Agendamento.ClienteId` já implica a clínica (via `Cliente.ClinicaId`), sem necessidade de joins extras para checar a que clínica um cliente pertence.
- É a opção com menos tabelas e menos decisões de sincronização — mais alinhada com o pedido de manter o sistema simples e com implementação via Haiku (menos abstrações para acertar).
- Efeito colateral aceitável: se a mesma pessoa usa duas clínicas do sistema, ela cadastra o contato duas vezes (uma por clínica). Isso é uma pequena redundância de dado, não um problema de integridade — e pode ser resolvido no futuro (Fase 7+) com uma tabela `Pessoa` global caso vire uma necessidade real.

Se no futuro isso incomodar, a migração é direta: criar `Pessoa` (por `GoogleSub`), e `Cliente` passa a ter `PessoaId` + `ClinicaId` como chave composta única, sem quebrar `Agendamento`/`Pagamento`, que continuam apontando para `Cliente.Id`.

### A.2 Diagrama (ER simplificado)

```mermaid
erDiagram
    CLINICA ||--o{ SERVICO : possui
    CLINICA ||--o{ CONFIGURACAO_ATENDIMENTO : possui
    CLINICA ||--o{ CONTA_RECEBIMENTO : possui
    CLINICA ||--o{ CLIENTE : possui
    CLINICA ||--o{ AGENDAMENTO : possui
    CLIENTE ||--o{ AGENDAMENTO : faz
    SERVICO ||--o{ AGENDAMENTO : referenciado_em
    AGENDAMENTO ||--o| PAGAMENTO : gera
    AGENDAMENTO }o--o| AGENDAMENTO : remarcado_para
```

### A.3 Especificação das tabelas

#### `clinicas`
| Coluna | Tipo | Regras |
|---|---|---|
| `id` | `uuid` | PK, `default gen_random_uuid()` |
| `nome` | `varchar(150)` | not null |
| `cnpj` | `varchar(14)` | not null, unique (somente dígitos) |
| `slug` | `varchar(60)` | not null, **unique** — usado no link de acesso exclusivo da clínica (ex.: `sistema.com/{slug}`) |
| `email_contato` | `varchar(200)` | not null |
| `telefone_contato` | `varchar(20)` | not null |
| `endereco` | `varchar(300)` | null |
| `logo_url` | `varchar(500)` | null |
| `ativo` | `boolean` | not null, default `true` |
| `criado_em` | `timestamptz` | not null, default `now()` |

#### `servicos`
| Coluna | Tipo | Regras |
|---|---|---|
| `id` | `uuid` | PK |
| `clinica_id` | `uuid` | FK → `clinicas.id`, not null |
| `nome` | `varchar(120)` | not null |
| `descricao` | `varchar(500)` | null |
| `valor` | `numeric(10,2)` | not null, check `valor > 0` |
| `duracao_minutos` | `smallint` | null (se null, usa duração padrão da `configuracao_atendimento`) |
| `ativo` | `boolean` | not null, default `true` |
| `criado_em` | `timestamptz` | not null, default `now()` |
| Índice | `(clinica_id, ativo)` | acelera a listagem de serviços ativos por clínica |

#### `configuracoes_atendimento`
| Coluna | Tipo | Regras |
|---|---|---|
| `id` | `uuid` | PK |
| `clinica_id` | `uuid` | FK → `clinicas.id`, not null, **unique** (uma configuração por clínica na v1 — RF09 fica para uma tabela futura `servico_configuracao` se precisar de duração por serviço além do campo simples acima) |
| `dias_semana` | `smallint[]` ou `varchar(20)` (csv: `"1,2,3,4,5,6"`) | not null — 0=domingo…6=sábado |
| `hora_inicio` | `time` | not null |
| `hora_fim` | `time` | not null, check `hora_fim > hora_inicio` |
| `duracao_slot_minutos` | `smallint` | not null, default `60` |
| `intervalo_pausa_inicio` | `time` | null |
| `intervalo_pausa_fim` | `time` | null |
| `atualizado_em` | `timestamptz` | not null, default `now()` |

#### `contas_recebimento`
| Coluna | Tipo | Regras |
|---|---|---|
| `id` | `uuid` | PK |
| `clinica_id` | `uuid` | FK → `clinicas.id`, not null |
| `provedor` | `varchar(20)` | not null — valores esperados: `ASAAS`, `MERCADO_PAGO` (usar `enum` do C# mapeado como string, não `int`, para legibilidade direta no banco) |
| `chave_pix_ou_identificador` | `varchar(200)` | not null — chave Pix, ou identificador da conta no provedor |
| `credenciais_criptografadas` | `text` | not null — token/API key do provedor, **sempre armazenado criptografado** (RNF09), nunca em texto puro |
| `principal` | `boolean` | not null, default `false` |
| `ativo` | `boolean` | not null, default `true` |
| `criado_em` | `timestamptz` | not null, default `now()` |
| Índice único parcial | `(clinica_id) WHERE principal = true AND ativo = true` | garante **no máximo uma** conta principal ativa por clínica |

#### `clientes`
| Coluna | Tipo | Regras |
|---|---|---|
| `id` | `uuid` | PK |
| `clinica_id` | `uuid` | FK → `clinicas.id`, not null — ver decisão A.1 (cadastro isolado por clínica) |
| `google_sub` | `varchar(255)` | not null — ID estável da conta Google (claim `sub`), **não usar e-mail como chave** |
| `nome` | `varchar(150)` | not null |
| `email` | `varchar(200)` | not null |
| `telefone_whatsapp` | `varchar(20)` | not null |
| `criado_em` | `timestamptz` | not null, default `now()` |
| `atualizado_em` | `timestamptz` | not null, default `now()` |
| Índice único | `(clinica_id, google_sub)` | garante um cadastro por pessoa dentro de cada clínica |

#### `agendamentos`
| Coluna | Tipo | Regras |
|---|---|---|
| `id` | `uuid` | PK |
| `clinica_id` | `uuid` | FK → `clinicas.id`, not null (redundante com `cliente.clinica_id`, mas mantido explícito para simplificar o índice único de disponibilidade e as consultas do painel da clínica) |
| `cliente_id` | `uuid` | FK → `clientes.id`, not null |
| `servico_id` | `uuid` | FK → `servicos.id`, not null |
| `data_hora_inicio` | `timestamptz` | not null |
| `data_hora_fim` | `timestamptz` | not null |
| `status` | `varchar(20)` | not null — enum: `PENDENTE`, `CONFIRMADO`, `EXPIRADO`, `REMARCADO` (ver seção A.4) |
| `agendamento_origem_id` | `uuid` | FK → `agendamentos.id`, null — preenchido quando este registro nasceu de uma remarcação, aponta para o agendamento anterior |
| `criado_em` | `timestamptz` | not null, default `now()` |
| `atualizado_em` | `timestamptz` | not null, default `now()` |

#### `pagamentos`
| Coluna | Tipo | Regras |
|---|---|---|
| `id` | `uuid` | PK |
| `agendamento_id` | `uuid` | FK → `agendamentos.id`, not null, unique (1 pagamento por agendamento na v1) |
| `provedor` | `varchar(20)` | not null — `ASAAS` ou `MERCADO_PAGO`, o que foi efetivamente usado |
| `valor` | `numeric(10,2)` | not null |
| `status` | `varchar(20)` | not null — enum: `PENDENTE`, `CONFIRMADO`, `EXPIRADO`, `FALHOU` |
| `referencia_externa` | `varchar(200)` | not null — ID da cobrança no provedor |
| `qr_code_payload` | `text` | not null — copia-e-cola do Pix |
| `qr_code_imagem_base64` | `text` | null |
| `criado_em` | `timestamptz` | not null, default `now()` |
| `confirmado_em` | `timestamptz` | null |

### A.4 Constraint crítica — impedir dois agendamentos no mesmo horário (RN02)

```sql
CREATE UNIQUE INDEX ux_agendamento_horario_ativo
ON agendamentos (clinica_id, data_hora_inicio)
WHERE status IN ('PENDENTE', 'CONFIRMADO');
```

Isso garante, no nível do banco, que nunca existam dois agendamentos "vivos" (pendente ou confirmado) para o mesmo horário da mesma clínica — independentemente de quantas requisições simultâneas cheguem. A aplicação deve tratar a exceção de violação dessa constraint como "horário indisponível", nunca como um erro genérico 500.

### A.5 Enums usados

| Enum | Valores | Onde é usado |
|---|---|---|
| `StatusAgendamento` | `Pendente`, `Confirmado`, `Expirado`, `Remarcado` | `agendamentos.status` |
| `StatusPagamento` | `Pendente`, `Confirmado`, `Expirado`, `Falhou` | `pagamentos.status` |
| `ProvedorPagamento` | `Asaas`, `MercadoPago` | `contas_recebimento.provedor`, `pagamentos.provedor` |

Mapear cada enum do C# como `string` no banco (não como `int`), para o schema ficar legível diretamente em queries SQL manuais — importante numa fase de aprendizado/depuração.

---

*Este plano pode ser ajustado conforme prioridades mudarem — por exemplo, se preferir validar o login Google antes de tudo, ou inverter a ordem entre Fase 4 e 5.*
