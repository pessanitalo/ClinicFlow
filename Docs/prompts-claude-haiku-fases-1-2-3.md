# Prompts Prontos para o Claude Haiku — Fases 1, 2 e 3

> Como usar: cole os prompts **um de cada vez**, nesta ordem, na mesma sessão/conversa (assim o Haiku mantém o contexto do que já foi criado). Revise o resultado de cada prompt (o "Critério de aceite" no final de cada um te diz o que checar) antes de colar o próximo. Não pule etapas mesmo que pareçam repetitivas — é isso que evita retrabalho depois.

---

## Prompt 0 — Contexto do projeto (rodar uma vez, no início da sessão)

```
Vamos construir um sistema de agendamento para clínicas. Contexto técnico fixo para todo o projeto:

- Front-end: Blazor WebAssembly + MudBlazor
- Back-end: .NET Core 10 (Web API)
- Banco de dados: PostgreSQL
- ORM: Entity Framework Core, com Migrations
- Arquitetura em camadas: Domain (entidades, regras de negócio, interfaces) / Application (casos de uso) / Infrastructure (EF Core, repositórios, integrações externas) / Api (Web API) / Client (Blazor)
- Todas as entidades devem ter mapeamento EXPLÍCITO via Fluent API (IEntityTypeConfiguration<T> por entidade) — NUNCA usar tamanho de coluna padrão/implícito do EF Core. Todo campo de texto precisa de HasMaxLength() definido.
- Chaves primárias: sempre `Guid`, coluna `id`, tipo `uuid` no Postgres.
- Datas: sempre `DateTimeOffset` no C#, mapeado para `timestamptz` no Postgres.
- Enums do C# devem ser persistidos como `string` no banco (usar `.HasConversion<string>()`), nunca como número — isso é para o schema ficar legível em queries SQL manuais.
- Princípios: Clean Code e SOLID, evitando duplicação de lógica entre serviços.

Vou te pedir para implementar uma entidade/tarefa por vez. Não implemente nada além do que eu pedir explicitamente em cada prompt — se algo parecer faltando, pergunte antes de assumir.

Confirme que entendeu o contexto e aguarde o próximo prompt com a primeira entidade.
```

**Critério de aceite:** o Haiku só deve confirmar entendimento, sem gerar código ainda.

---

## FASE 1 — Modelagem de Dados

### Prompt 1.1 — Entidade `Clinica`

```
Implemente a entidade `Clinica` no projeto Domain e seu mapeamento Fluent API no projeto Infrastructure.

Tabela: `clinicas`
Colunas:
- id: uuid, PK, gerado no banco (gen_random_uuid())
- nome: varchar(150), obrigatório
- cnpj: varchar(14), obrigatório, único (somente dígitos, sem máscara)
- slug: varchar(60), obrigatório, único — usado na URL de acesso exclusivo da clínica (ex.: sistema.com/{slug})
- email_contato: varchar(200), obrigatório
- telefone_contato: varchar(20), obrigatório
- endereco: varchar(300), opcional
- logo_url: varchar(500), opcional
- ativo: boolean, obrigatório, default true
- criado_em: timestamptz, obrigatório, default now()

Gere:
1. A classe `Clinica` no Domain (propriedades com tipos C# apropriados).
2. A classe `ClinicaConfiguration : IEntityTypeConfiguration<Clinica>` no Infrastructure, com todos os HasMaxLength, HasColumnType, IsRequired e os dois índices únicos (cnpj e slug).

Não crie ainda o DbContext nem a Migration — isso vem em um prompt separado depois que todas as entidades estiverem prontas.
```

**Critério de aceite:** confira se `cnpj` e `slug` têm índice único, e se nenhum `varchar` ficou sem tamanho.

---

### Prompt 1.2 — Entidade `Servico`

```
Implemente a entidade `Servico` no Domain e seu mapeamento Fluent API no Infrastructure, seguindo o mesmo padrão da entidade Clinica que você já criou.

Tabela: `servicos`
Colunas:
- id: uuid, PK
- clinica_id: uuid, FK para clinicas.id, obrigatório
- nome: varchar(120), obrigatório
- descricao: varchar(500), opcional
- valor: numeric(10,2), obrigatório, com check constraint valor > 0
- duracao_minutos: smallint (short em C#), opcional/nulável — se nulo, o sistema usa a duração padrão configurada na agenda da clínica
- ativo: boolean, obrigatório, default true
- criado_em: timestamptz, obrigatório, default now()

Também crie um índice composto (clinica_id, ativo) para acelerar a listagem de serviços ativos por clínica.

Gere a classe `Servico` no Domain e `ServicoConfiguration` no Infrastructure.
```

**Critério de aceite:** o check constraint de `valor > 0` e o índice composto `(clinica_id, ativo)` precisam estar presentes.

---

### Prompt 1.3 — Entidade `ConfiguracaoAtendimento`

```
Implemente a entidade `ConfiguracaoAtendimento` no Domain e seu mapeamento Fluent API no Infrastructure.

Tabela: `configuracoes_atendimento`
Colunas:
- id: uuid, PK
- clinica_id: uuid, FK para clinicas.id, obrigatório, ÚNICO (cada clínica tem só uma configuração de atendimento por enquanto)
- dias_semana: varchar(20), obrigatório — string separada por vírgula com os dias em que a clínica atende, onde 0 = domingo e 6 = sábado (ex.: "1,2,3,4,5,6" para segunda a sábado)
- hora_inicio: time (TimeOnly em C#), obrigatório
- hora_fim: time (TimeOnly em C#), obrigatório, com check constraint hora_fim > hora_inicio
- duracao_slot_minutos: smallint, obrigatório, default 60
- intervalo_pausa_inicio: time, opcional
- intervalo_pausa_fim: time, opcional
- atualizado_em: timestamptz, obrigatório, default now()

Gere a classe `ConfiguracaoAtendimento` no Domain e `ConfiguracaoAtendimentoConfiguration` no Infrastructure.
```

**Critério de aceite:** `clinica_id` precisa ser único (não só FK), e o check constraint `hora_fim > hora_inicio` precisa aparecer.

---

### Prompt 1.4 — Entidade `ContaRecebimento`

```
Implemente a entidade `ContaRecebimento` no Domain e seu mapeamento Fluent API no Infrastructure.

Tabela: `contas_recebimento`
Colunas:
- id: uuid, PK
- clinica_id: uuid, FK para clinicas.id, obrigatório
- provedor: varchar(20), obrigatório — valores possíveis: "ASAAS" ou "MERCADO_PAGO". Crie um enum C# `ProvedorPagamento { Asaas, MercadoPago }` e mapeie com HasConversion<string>()
- chave_pix_ou_identificador: varchar(200), obrigatório
- credenciais_criptografadas: text, obrigatório — vai guardar o token/API key do provedor SEMPRE criptografado (a lógica de criptografia/decriptografia não é parte deste prompt, só o campo no banco)
- principal: boolean, obrigatório, default false
- ativo: boolean, obrigatório, default true
- criado_em: timestamptz, obrigatório, default now()

Crie também um ÍNDICE ÚNICO PARCIAL: garanta que só pode existir uma conta com principal = true E ativo = true por clinica_id. Em SQL isso seria:
CREATE UNIQUE INDEX ux_conta_recebimento_principal_ativa ON contas_recebimento (clinica_id) WHERE principal = true AND ativo = true;

No EF Core, crie esse índice parcial usando HasFilter() na configuração Fluent API.

Gere a classe `ContaRecebimento` no Domain (incluindo o enum ProvedorPagamento) e `ContaRecebimentoConfiguration` no Infrastructure.
```

**Critério de aceite:** o índice único precisa ter a cláusula `HasFilter` com a condição exata acima — sem isso, nada impede duas contas "principais" ativas ao mesmo tempo.

---

### Prompt 1.5 — Entidade `Cliente`

```
Implemente a entidade `Cliente` no Domain e seu mapeamento Fluent API no Infrastructure.

Tabela: `clientes`
Colunas:
- id: uuid, PK
- clinica_id: uuid, FK para clinicas.id, obrigatório — IMPORTANTE: cada Cliente pertence a UMA ÚNICA clínica (não é um cadastro compartilhado entre clínicas)
- google_sub: varchar(255), obrigatório — é o identificador estável (claim "sub") da conta Google do paciente. NÃO usar e-mail como identificador de login, só como dado de contato.
- nome: varchar(150), obrigatório
- email: varchar(200), obrigatório
- telefone_whatsapp: varchar(20), obrigatório
- criado_em: timestamptz, obrigatório, default now()
- atualizado_em: timestamptz, obrigatório, default now()

Crie um índice único composto em (clinica_id, google_sub) — garante um único cadastro por pessoa dentro de cada clínica.

Gere a classe `Cliente` no Domain e `ClienteConfiguration` no Infrastructure.
```

**Critério de aceite:** confirme que o índice único é composto (`clinica_id` + `google_sub` juntos), não dois índices separados.

---

### Prompt 1.6 — Entidade `Agendamento` (a mais importante — revise com atenção)

```
Implemente a entidade `Agendamento` no Domain e seu mapeamento Fluent API no Infrastructure. Esta é a entidade mais crítica do sistema, preste atenção especial na constraint de unicidade descrita abaixo.

Tabela: `agendamentos`
Colunas:
- id: uuid, PK
- clinica_id: uuid, FK para clinicas.id, obrigatório
- cliente_id: uuid, FK para clientes.id, obrigatório
- servico_id: uuid, FK para servicos.id, obrigatório
- data_hora_inicio: timestamptz, obrigatório
- data_hora_fim: timestamptz, obrigatório
- status: varchar(20), obrigatório — crie um enum C# `StatusAgendamento { Pendente, Confirmado, Expirado, Remarcado }`, mapeado com HasConversion<string>()
- agendamento_origem_id: uuid, FK para agendamentos.id (auto-relacionamento), OPCIONAL — preenchido quando este agendamento nasceu de uma remarcação, apontando para o agendamento anterior
- criado_em: timestamptz, obrigatório, default now()
- atualizado_em: timestamptz, obrigatório, default now()

CONSTRAINT MAIS IMPORTANTE DO SISTEMA — crie este índice único parcial exatamente assim:
CREATE UNIQUE INDEX ux_agendamento_horario_ativo ON agendamentos (clinica_id, data_hora_inicio) WHERE status IN ('Pendente', 'Confirmado');

Esse índice garante que NUNCA existam dois agendamentos "vivos" (pendente ou confirmado) para o mesmo horário da mesma clínica, mesmo com requisições simultâneas. Implemente usando HasFilter() no EF Core com essa condição.

Gere a classe `Agendamento` no Domain (incluindo o enum StatusAgendamento) e `AgendamentoConfiguration` no Infrastructure.

Depois de gerar o código, me explique em texto como esse índice único vai se comportar se dois usuários tentarem inserir um Agendamento no mesmo horário ao mesmo tempo — quero confirmar que você entendeu a mecânica antes de seguirmos.
```

**Critério de aceite:** este é o prompt mais importante de revisar. Confirme que o `HasFilter` está com a string exata `status IN ('Pendente', 'Confirmado')` (atenção a maiúsculas/minúsculas dos valores do enum salvos como string) e leia a explicação que o Haiku devolveu — se a explicação estiver errada ou vaga, peça pra ele refazer antes de aceitar o código.

---

### Prompt 1.7 — Entidade `Pagamento`

```
Implemente a entidade `Pagamento` no Domain e seu mapeamento Fluent API no Infrastructure.

Tabela: `pagamentos`
Colunas:
- id: uuid, PK
- agendamento_id: uuid, FK para agendamentos.id, obrigatório, ÚNICO (um pagamento por agendamento)
- provedor: varchar(20), obrigatório — reutilize o enum ProvedorPagamento já criado (Asaas, MercadoPago)
- valor: numeric(10,2), obrigatório
- status: varchar(20), obrigatório — crie um enum C# `StatusPagamento { Pendente, Confirmado, Expirado, Falhou }`, mapeado com HasConversion<string>()
- referencia_externa: varchar(200), obrigatório — ID da cobrança no provedor de pagamento
- qr_code_payload: text, obrigatório — o código copia-e-cola do Pix
- qr_code_imagem_base64: text, opcional
- criado_em: timestamptz, obrigatório, default now()
- confirmado_em: timestamptz, opcional

Gere a classe `Pagamento` no Domain (incluindo o enum StatusPagamento) e `PagamentoConfiguration` no Infrastructure.
```

**Critério de aceite:** `agendamento_id` precisa ser único, não só FK.

---

### Prompt 1.8 — DbContext e Migration

```
Agora crie o `AppDbContext` no projeto Infrastructure, registrando um DbSet para cada entidade que criamos nesta conversa: Clinica, Servico, ConfiguracaoAtendimento, ContaRecebimento, Cliente, Agendamento, Pagamento.

No OnModelCreating, aplique todas as IEntityTypeConfiguration criadas via `modelBuilder.ApplyConfigurationsFromAssembly()`.

Depois, gere o comando de criação da migration inicial (ex.: `dotnet ef migrations add InicialCompleta`) e liste, em texto, todas as tabelas e índices que essa migration deve conter, para eu conferir antes de rodar `dotnet ef database update`.
```

**Critério de aceite:** confira a lista de tabelas/índices que o Haiku devolveu contra o Anexo A do plano de implementação — principalmente os 3 índices únicos parciais/compostos (conta principal, cliente por clínica, e o de agendamento por horário). Só rode a migration depois de bater tudo.

---

## FASE 2 — Gestão de Clínica (Back-office)

> Faça um prompt por recurso (Servico, ConfiguracaoAtendimento, ContaRecebimento), não peça os três de uma vez.

### Prompt 2.1 — CRUD de `Servico` (API)

```
Crie os endpoints de API para gerenciar Servico, no projeto Api, usando a entidade e configuração já criadas:

- GET /api/clinicas/{clinicaId}/servicos — lista todos os serviços da clínica (ativos e inativos)
- GET /api/clinicas/{clinicaId}/servicos/ativos — lista só os ativos (endpoint usado pela tela do paciente)
- POST /api/clinicas/{clinicaId}/servicos — cria um serviço novo
- PUT /api/clinicas/{clinicaId}/servicos/{id} — edita nome, descricao, valor, duracao_minutos
- PATCH /api/clinicas/{clinicaId}/servicos/{id}/status — alterna ativo/inativo (NUNCA excluir o registro do banco)

Use DTOs de entrada/saída no projeto Shared/Contracts, não exponha a entidade do Domain diretamente na API. Valide que valor > 0 e nome não vazio antes de salvar.
```

**Critério de aceite:** não deve existir nenhum endpoint de DELETE físico de serviço — só o PATCH de status (RF05).

---

### Prompt 2.2 — CRUD de `ConfiguracaoAtendimento` (API)

```
Crie os endpoints de API para gerenciar ConfiguracaoAtendimento, no projeto Api:

- GET /api/clinicas/{clinicaId}/configuracao-atendimento — retorna a configuração da clínica (ou 404 se ainda não configurada)
- PUT /api/clinicas/{clinicaId}/configuracao-atendimento — cria OU atualiza a configuração (como só existe uma por clínica, trate como upsert)

Valide: hora_fim > hora_inicio, dias_semana contém apenas números de 0 a 6, duracao_slot_minutos > 0.

Use DTOs no Shared/Contracts.
```

**Critério de aceite:** o PUT precisa fazer upsert (criar se não existir, atualizar se já existir) e não deve ser possível salvar `hora_fim <= hora_inicio`.

---

### Prompt 2.3 — CRUD de `ContaRecebimento` (API)

```
Crie os endpoints de API para gerenciar ContaRecebimento, no projeto Api:

- GET /api/clinicas/{clinicaId}/contas-recebimento — lista todas as contas da clínica
- POST /api/clinicas/{clinicaId}/contas-recebimento — cria uma nova conta
- PUT /api/clinicas/{clinicaId}/contas-recebimento/{id} — edita a chave/identificador
- PATCH /api/clinicas/{clinicaId}/contas-recebimento/{id}/status — ativa/inativa
- PATCH /api/clinicas/{clinicaId}/contas-recebimento/{id}/definir-principal — marca esta conta como principal e desmarca qualquer outra que estivesse principal para a mesma clínica (faça isso em uma transação)

Lembre-se: o banco já tem o índice único parcial que impede duas contas principais ativas ao mesmo tempo — mesmo assim, implemente a troca de "principal" corretamente na aplicação (desmarcar a antiga antes/na mesma transação de marcar a nova), para não depender só do banco rejeitar e dar erro pro usuário.

Use DTOs no Shared/Contracts.
```

**Critério de aceite:** teste marcar uma segunda conta como principal e confirme que a primeira foi automaticamente desmarcada (não deve dar erro de índice único).

---

### Prompt 2.4 — Telas Blazor do painel da clínica

```
Crie as páginas Blazor (usando componentes MudBlazor) para o painel administrativo da clínica, consumindo os endpoints de API já criados:

1. Página de Serviços: tabela (MudTable) listando nome, valor, duração, status (ativo/inativo com um MudSwitch), botão de editar e botão de novo serviço (abre um MudDialog com formulário)
2. Página de Configuração de Atendimento: formulário único com os dias da semana (checkboxes), hora início/fim (MudTimePicker), duração do slot, e os campos opcionais de pausa
3. Página de Contas de Recebimento: tabela listando provedor, chave/identificador, status, com botão de "tornar principal" e toggle de ativo/inativo

Todas as chamadas de API devem tratar erro de validação e mostrar a mensagem via MudSnackbar.
```

**Critério de aceite:** navegue pelas 3 telas manualmente e confirme que cada ação (criar, editar, ativar/inativar, tornar principal) reflete corretamente no banco.

---

## FASE 3 — Motor de Disponibilidade e Fluxo de Agendamento

### Prompt 3.1 — Serviço de geração de slots disponíveis

```
Crie um serviço `GeradorDeSlotsDisponiveis` no projeto Application/Domain que, dado um clinicaId, servicoId e uma data, retorna a lista de horários (slots) disponíveis para agendamento.

Regras:
1. Buscar a ConfiguracaoAtendimento da clínica (dias_semana, hora_inicio, hora_fim, duracao_slot_minutos, pausa).
2. Se o dia da semana da data pedida não estiver em dias_semana, retornar lista vazia.
3. Gerar os slots entre hora_inicio e hora_fim, pulando o intervalo de pausa se configurado, usando duracao_slot_minutos como intervalo (ou duracao_minutos do Servico, se ele tiver um valor específico).
4. Excluir da lista qualquer slot que já tenha um Agendamento com status Pendente ou Confirmado naquele clinica_id + data_hora_inicio.
5. Excluir slots no passado (comparando com a data/hora atual).

Escreva também testes unitários cobrindo: dia sem atendimento, slot já ocupado, slot no passado, e configuração com intervalo de pausa.
```

**Critério de aceite:** rode os testes unitários pedidos e confirme que todos passam antes de seguir.

---

### Prompt 3.2 — Endpoint de reserva (o mais sensível desta fase)

```
Crie o endpoint POST /api/clinicas/{clinicaId}/agendamentos que reserva um horário para um cliente, seguindo EXATAMENTE este fluxo:

1. Receber clienteId, servicoId, dataHoraInicio.
2. Calcular dataHoraFim com base na duração do serviço/configuração.
3. Tentar inserir diretamente um novo Agendamento com status = Pendente (NÃO faça uma consulta de "está livre?" antes como forma de garantir a reserva — isso é só para a tela, a garantia real é a constraint do banco).
4. Se o SaveChangesAsync lançar uma exceção de violação de índice único (DbUpdateException com constraint ux_agendamento_horario_ativo), capturar especificamente esse erro e retornar HTTP 409 Conflict com a mensagem "Este horário acabou de ser reservado por outro cliente, escolha outro horário."
5. Se salvar com sucesso, retornar o Agendamento criado com status 201 Created.

Depois, escreva um teste de integração que dispara DUAS requisições simultâneas (em paralelo, ex.: usando Task.WhenAll) para o mesmo clinicaId + dataHoraInicio, e verifica que exatamente UMA teve sucesso (201) e a outra recebeu 409.
```

**Critério de aceite:** este teste de concorrência é o mais importante do projeto todo — não aceite o código sem rodar esse teste e ver ele passar de verdade.

---

### Prompt 3.3 — Job de expiração de agendamentos pendentes

```
Crie um BackgroundService chamado ExpiradorDeAgendamentosPendentes que roda a cada 1 minuto e:

1. Busca todos os Agendamentos com status = Pendente onde criado_em + TempoLimiteMinutos < DateTimeOffset.UtcNow
2. Atualiza o status desses agendamentos para Expirado
3. TempoLimiteMinutos deve vir de appsettings.json (chave "Agendamento:TempoLimiteExpiracaoMinutos"), com valor padrão de 15 se não configurado

Registre o serviço no Program.cs. Escreva um teste que cria um agendamento pendente com criado_em no passado (simulando que já expirou) e confirma que o job muda o status corretamente.
```

**Critério de aceite:** confirme que o valor de 15 minutos está configurável via appsettings, não hardcoded no código.

---

### Prompt 3.4 — Telas Blazor do fluxo do cliente

```
Crie as páginas Blazor (MudBlazor) do fluxo de agendamento do paciente:

1. Página de seleção de serviço: lista os serviços ativos da clínica (nome, descrição, valor) usando GET /api/clinicas/{clinicaId}/servicos/ativos
2. Página de calendário: mostra os slots disponíveis para o serviço escolhido em uma data selecionada, consumindo o GeradorDeSlotsDisponiveis via um endpoint GET a ser criado (GET /api/clinicas/{clinicaId}/slots-disponiveis?servicoId=X&data=Y)
3. Ao clicar em um horário, chama o POST /api/clinicas/{clinicaId}/agendamentos:
   - Desabilite o botão imediatamente após o clique para evitar duplo clique
   - Se a resposta for 409, mostre a mensagem de erro e recarregue a lista de slots disponíveis automaticamente
   - Se for 201, navegue para uma tela de "aguardando pagamento" (pode ser um placeholder por enquanto, a integração real de pagamento vem na próxima fase)
```

**Critério de aceite:** simule manualmente (duas abas do navegador) tentando reservar o mesmo horário e confirme que uma das abas recebe a mensagem de erro.

---

## Depois da Fase 3

Antes de avançar para a Fase 4 (pagamento), rode uma revisão geral pedindo ao Haiku:

```
Revise todo o código gerado até agora (entidades, configurações do EF Core, endpoints e telas da Fase 1 a 3) e me aponte:
1. Qualquer coluna de texto sem HasMaxLength definido
2. Qualquer lugar onde a regra de "não pode haver dois agendamentos no mesmo horário" poderia ser violada por um caminho de código que não passa pelo endpoint POST /agendamentos
3. Qualquer duplicação de lógica entre os CRUDs de Servico, ConfiguracaoAtendimento e ContaRecebimento que poderia virar um serviço genérico compartilhado
```

Isso serve como uma checagem de sanidade final antes de destravar o pagamento (Fase 4), que é onde entra dinheiro de verdade (mesmo em sandbox).
