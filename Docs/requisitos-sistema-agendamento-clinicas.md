# Requisitos do Sistema de Agendamento para Clínicas

## 1. Visão Geral

Sistema web desenvolvido em **Blazor WebAssembly** (front-end) e **.NET Core 10** (back-end) para gerenciamento de agendamentos de clínicas, com integração ao **Google Agenda**, autenticação via **Login com Google**, emissão de **QR Code para pagamento via Pix** e confirmação automática de horários mediante confirmação de pagamento.

O sistema deve suportar múltiplas clínicas (multi-tenant) na mesma plataforma, cada uma com sua própria configuração de serviços, horários de atendimento e conta(s) de recebimento. **Do ponto de vista do paciente, porém, o acesso é sempre restrito a uma única clínica por vez**: o paciente entra no sistema por meio de um link/ambiente específico daquela clínica (ex.: URL exclusiva ou subdomínio da clínica) e, a partir daí, enxerga **apenas** a lista de serviços, horários e valores daquela clínica — não existe tela de busca/seleção entre clínicas dentro do sistema. Isso preserva o isolamento multi-tenant no back-end (cada clínica só acessa seus próprios dados) e, adicionalmente, restringe a experiência do paciente a uma única clínica por vez na camada de front-end.

> 📌 **Assumido para fins de documentação:** cada clínica possui um link de acesso próprio (ex.: `sistema.com/{slug-da-clinica}`), divulgado pela própria clínica aos seus pacientes (site, redes sociais, WhatsApp, QR Code impresso no consultório etc.). Esse ponto está listado na seção 6 (Pontos em Aberto) para validação/definição final do mecanismo exato (subdomínio, path por slug, ou outro).

**Stack técnica definida:**
- Front-end: Blazor WebAssembly + **MudBlazor** (biblioteca de componentes visuais)
- Back-end: **.NET Core 10**
- Banco de dados: **PostgreSQL**
- ORM: Entity Framework Core, com **Migrations** e **mapeamento explícito de cada entidade** (evitando colunas com tamanho máximo padrão/não controlado)
- Autenticação: **Login via Google** (OAuth)
- Pagamentos: **ASAAS** e **Mercado Pago**, integrados via **HttpClient puro** (sem SDKs/bibliotecas de terceiros)
- Containerização do projeto (Docker) — **planejada para uma etapa futura**
- Princípios de **Clean Code** e **SOLID**, evitando *code smells* e duplicação de serviços/métodos

> ⚠️ Até o momento, **nenhuma conta foi configurada** nos serviços de pagamento (ASAAS/Mercado Pago) nem no Google para autenticação/OAuth. Essas configurações são pré-requisitos antes de iniciar as integrações reais.

---

## 2. Perfis de Usuário

- **Administrador da Clínica**: gerencia serviços, horários, contas de recebimento e visualiza agendamentos (e os contatos dos pacientes) **apenas da própria clínica**.
- **Cliente/Paciente**: acessa o ambiente de **uma única clínica** (a partir do link específico dela), seleciona o serviço, a data/horário disponível e realiza o pagamento. O paciente não navega nem enxerga outras clínicas cadastradas na plataforma.
- (Opcional/avaliar) **Administrador Geral do Sistema**: gerencia cadastro de clínicas, planos, monitoramento dos serviços de pagamento. Este perfil é o único com visão sobre múltiplas clínicas simultaneamente.

**Autenticação:** todos os perfis devem realizar login por meio de **conta Google (OAuth)** — não haverá cadastro de usuário/senha própria do sistema.

---

## 3. Requisitos Funcionais

### 3.1 Cadastro e Gestão de Clínicas
- RF01. Cada clínica deve poder se cadastrar no sistema com dados básicos (nome, CNPJ, contato, endereço, logo, etc.).
- RF02. Cada clínica deve ter uma área administrativa própria (painel).

### 3.2 Gestão de Serviços
- RF03. A clínica deve poder cadastrar serviços prestados, informando: nome, descrição, valor e duração (se a duração for diferente do intervalo padrão configurado).
- RF04. A clínica deve poder editar os dados de um serviço já cadastrado.
- RF05. A clínica deve poder **inativar/ativar** um serviço através de um botão de status, sem excluí-lo (para preservar histórico de agendamentos antigos).
- RF06. Serviços inativos não devem aparecer na lista de opções para o cliente no momento do agendamento.

### 3.3 Configuração de Horários de Atendimento
- RF07. Cada clínica deve configurar sua própria agenda de disponibilidade, incluindo:
  - Dias da semana em que atende (ex.: segunda a sábado);
  - Horário de início e término do atendimento (ex.: 9h às 19h);
  - Intervalo de duração padrão de cada atendimento/slot (ex.: 1h, 30min);
  - (Opcional) Intervalos de pausa (ex.: horário de almoço), feriados e bloqueios pontuais de datas/horários específicos.
- RF08. O sistema deve gerar automaticamente os horários (slots) disponíveis com base nessa configuração.
- RF09. Deve ser possível que a clínica defina configurações diferentes por serviço, caso um serviço específico exija duração diferente do padrão (avaliar necessidade).

### 3.4 Integração com Google Agenda
- RF10. Cada clínica deve poder conectar/autorizar sua própria conta do Google Agenda (OAuth).
- RF11. Ao confirmar um agendamento, o sistema deve criar automaticamente um evento na agenda do Google da clínica correspondente, com os dados do cliente e do serviço.
- RF12. O sistema deve verificar a disponibilidade real do horário considerando também eventos já existentes na agenda do Google (evitando conflitos/duplo agendamento).
- RF13. Caso um agendamento seja cancelado, o evento correspondente deve ser removido/atualizado na agenda do Google.

### 3.5 Fluxo de Agendamento do Cliente
- RF14. O cliente acessa diretamente o ambiente da clínica (via link/URL específico daquela clínica) e realiza login com sua conta Google. **Não há etapa de seleção de clínica dentro do sistema** — o sistema já exibe apenas os dados da clínica correspondente ao link acessado.
- RF15. O cliente deve poder selecionar o serviço (dentre a lista de serviços ativos daquela clínica, com nome, descrição e valor visíveis), a data e o horário disponível (com base nos slots livres da clínica).
- RF16. O sistema deve bloquear temporariamente o horário selecionado enquanto o pagamento estiver pendente, para evitar que dois clientes agendem o mesmo horário simultaneamente.
- RF17. O sistema deve liberar o horário automaticamente caso o pagamento não seja concluído dentro de um prazo definido (ex.: 15 minutos).
- RF17.1. No primeiro agendamento do paciente naquela clínica (ou sempre que os dados estiverem ausentes/desatualizados), o sistema deve **coletar e confirmar os dados de contato do paciente** — nome completo, telefone/WhatsApp e e-mail — antes de permitir a geração do QR Code de pagamento. Esses dados devem ficar vinculados ao paciente e a cada agendamento realizado.
- RF17.2. Os dados de contato do paciente devem poder ser **atualizados pelo próprio paciente** a qualquer momento em sua área (ver RF33), garantindo que a clínica sempre tenha uma forma válida de contatá-lo.

### 3.6 Pagamento via Pix
- RF18. O sistema deve gerar um **QR Code Pix** para pagamento referente ao serviço selecionado.
- RF19. O sistema deve monitorar/receber a confirmação do pagamento (via webhook ou consulta periódica ao provedor de pagamento).
- RF20. Ao confirmar o pagamento, o sistema deve automaticamente:
  - Efetivar o agendamento no sistema;
  - Criar o evento correspondente na agenda do Google da clínica;
  - Notificar o cliente e a clínica sobre a confirmação, utilizando os dados de contato do paciente coletados em RF17.1 (e-mail/WhatsApp/notificação no sistema — canal(is) exato(s) a definir, ver seção 6).
- RF21. O sistema deve suportar **dois provedores de pagamento Pix definidos: ASAAS e Mercado Pago**, sendo um configurado como principal e o outro como backup:
  - Caso o provedor principal esteja indisponível (erro/timeout), o sistema deve automaticamente utilizar o provedor backup para gerar a cobrança;
  - A escolha do provedor utilizado deve ser registrada no agendamento/transação para fins de auditoria;
  - A integração com ambos os provedores deve ser feita **exclusivamente via `HttpClient` nativo do .NET**, sem uso de SDKs/bibliotecas de terceiros para comunicação com as APIs de pagamento.
- RF22. Deve ser possível acompanhar o status do pagamento (pendente, confirmado, expirado, falhou) tanto pelo cliente quanto pela clínica.
- RF22.1. **A única forma de pagamento aceita é Pix.** O sistema **não deve** oferecer, aceitar ou processar pagamentos via cartão de crédito (nem outras formas de pagamento) em nenhuma etapa do fluxo.

### 3.7 Contas para Recebimento (Clínica)
- RF23. Cada clínica deve poder cadastrar uma ou mais **contas/chaves para recebimento via Pix** (ex.: chave Pix, dados bancários, conta em gateway de pagamento).
- RF24. Caso a clínica tenha mais de uma conta cadastrada, deve ser possível definir qual conta é a **principal/padrão** para recebimento.
- RF25. A clínica deve poder ativar/inativar/editar/remover contas cadastradas.
- RF26. (Avaliar) Possibilidade de vincular contas diferentes a serviços diferentes.

### 3.8 Painel da Clínica
- RF27. Visualização da agenda/horários ocupados e disponíveis.
- RF28. Visualização de histórico de agendamentos e pagamentos, incluindo os **dados de contato do paciente** (nome, telefone/WhatsApp e e-mail) associados a cada agendamento, para uso em caso de necessidade de remarcação ou comunicação sobre o atendimento.
- RF29. Gestão de serviços (cadastro/edição/inativação).
- RF30. Gestão de horários de atendimento.
- RF31. Gestão de contas de recebimento.
- RF32. Configuração/reconexão da integração com Google Agenda.

### 3.9 Painel/Área do Cliente
- RF33. Visualização dos próprios agendamentos (futuros e histórico).
- RF33.1. Visualização e edição dos próprios dados de contato (nome, telefone/WhatsApp e e-mail), mantendo-os sempre atualizados para que a clínica possa contatá-lo quando necessário (ex.: remarcação).
- RF34. **Não é permitido cancelar um agendamento já pago.** O cliente poderá apenas solicitar a **remarcação** do agendamento para uma nova data/horário futuro disponível, mantendo o mesmo pagamento já efetuado.
- RF35. Reenvio/consulta do QR Code de pagamento enquanto o agendamento estiver pendente.

### 3.10 Política de Cancelamento e Reembolso
- RF36. **Agendamentos com pagamento confirmado não podem ser cancelados.**
- RF37. A única ação disponível após o pagamento confirmado é a **remarcação** para uma nova data/horário futuro, sujeita à disponibilidade da clínica.
- RF38. **Não haverá extorno/reembolso do valor pago ao cliente** em nenhuma hipótese dentro do sistema (nem parcial, nem total).
- RF39. Ao remarcar, o horário anteriormente reservado deve ser liberado na agenda (sistema e Google Agenda) e o novo horário deve ser bloqueado/confirmado automaticamente, sem gerar nova cobrança.

---

## 4. Requisitos Não Funcionais

- RNF01. O sistema deve ser desenvolvido em **Blazor WebAssembly** no front-end, utilizando **MudBlazor** como biblioteca de componentes de UI.
- RNF02. O back-end deve ser desenvolvido em **.NET Core 10**.
- RNF03. O banco de dados deve ser **PostgreSQL**.
- RNF04. O acesso a dados deve utilizar **Entity Framework Core com Migrations**, permitindo versionamento e evolução controlada do schema do banco.
- RNF05. **Cada entidade deve ter seu mapeamento explícito** (Fluent API ou Data Annotations detalhadas), definindo tamanhos de coluna, tipos e restrições adequadas — evitando o uso de tamanhos máximos/padrão gerados automaticamente pelo EF Core.
- RNF06. A integração com os serviços de pagamento (ASAAS e Mercado Pago) deve ser feita **exclusivamente via `HttpClient`**, sem dependência de SDKs/bibliotecas de terceiros, visando maior controle e evitar problemas de compatibilidade já enfrentados anteriormente.
- RNF07. Autenticação do sistema via **Login com Google (OAuth 2.0 / OpenID Connect)**.
- RNF08. Comunicação assíncrona e responsiva para atualização de disponibilidade de horários em tempo real (ou near real-time), evitando conflitos de agendamento.
- RNF09. Segurança nas integrações (OAuth para Google Agenda e login, credenciais de pagamento armazenadas de forma segura/criptografada).
- RNF10. Alta disponibilidade no fluxo de pagamento, garantida pela redundância entre ASAAS e Mercado Pago.
- RNF11. Auditoria/log de todas as transações de pagamento e alterações de agendamento.
- RNF12. Escalabilidade para suportar múltiplas clínicas simultaneamente (arquitetura multi-tenant).
- RNF13. Conformidade com LGPD no tratamento de dados pessoais dos clientes.
- RNF14. Aplicação de boas práticas de **Clean Code** e princípios **SOLID** em toda a base de código, evitando *code smells* e duplicação de lógica entre serviços e métodos.
- RNF15. O projeto deve ser preparado, em uma etapa futura, para **containerização (Docker)** — recomenda-se já manter configurações (connection strings, credenciais, URLs) parametrizadas via variáveis de ambiente/appsettings, facilitando essa evolução.

---

## 5. Regras de Negócio Importantes

- RN01. Um horário só é considerado confirmado após a confirmação efetiva do pagamento.
- RN02. Não deve ser possível haver dois agendamentos confirmados para o mesmo horário/mesma clínica.
- RN03. Serviços inativados não podem ser selecionados em novos agendamentos, mas permanecem visíveis em agendamentos/históricos anteriores.
- RN04. A troca entre o provedor de pagamento principal (ASAAS) e o backup (Mercado Pago) — ou vice-versa, conforme configuração — deve ser transparente para o cliente.
- RN05. Cada clínica só enxerga e gerencia seus próprios dados (serviços, horários, contas, agendamentos) — isolamento entre clínicas. Da mesma forma, **cada paciente só enxerga e interage com uma única clínica por vez** dentro do sistema, sem acesso a listas ou dados de outras clínicas cadastradas na plataforma.
- RN06. **Agendamento pago não pode ser cancelado** — a única alteração possível é a remarcação para data/horário futuro.
- RN07. **Não há reembolso/extorno de valores** pagos pelo cliente em nenhuma circunstância dentro do sistema.
- RN08. **Apenas pagamentos via Pix são aceitos.** Cartão de crédito e outras formas de pagamento não devem ser oferecidas em nenhuma tela ou endpoint do sistema.
- RN09. Não é permitido gerar o QR Code de pagamento sem que os dados de contato do paciente (nome, telefone/WhatsApp e e-mail) estejam preenchidos e válidos.

---

## 6. Pontos em Aberto / A Definir

- **Mecanismo de acesso exclusivo por clínica**: definir tecnicamente como o sistema identificará a qual clínica o paciente pertence ao acessar o sistema — opções possíveis: (a) subdomínio por clínica (`clinica-x.sistema.com`), (b) path/slug único (`sistema.com/clinica-x`), (c) link com token exclusivo por clínica. Este documento assume a opção (a) ou (b) como ponto de partida, a confirmar antes do detalhamento técnico.
- **Cadastro/vínculo do paciente à clínica**: ao logar via Google, se for a primeira vez do paciente naquela clínica, o sistema deve tratá-lo como "novo paciente daquela clínica" (mesmo que o e-mail Google já exista em outra clínica) — confirmar se o cadastro do paciente é global (um único cadastro de pessoa reaproveitado entre clínicas, com contato podendo ser diferente por clínica) ou totalmente isolado por clínica.
- **Configuração de contas nos serviços de pagamento**: ainda não há conta criada/configurada no ASAAS nem no Mercado Pago (necessário antes de iniciar as integrações reais; pode-se usar ambientes sandbox/homologação enquanto isso).
- **Configuração do OAuth do Google**: ainda não há projeto configurado no Google Cloud Console para login (OAuth) nem para a API do Google Agenda (Client ID/Secret pendentes).
- Regras de prazo/limite para remarcação (ex.: até quantas horas antes é permitido remarcar? Há limite de quantidade de remarcações por agendamento?).
- Notificações: quais canais serão usados (e-mail, WhatsApp, SMS, push)?
- Necessidade de aplicativo mobile ou apenas versão web responsiva.
- Regras específicas de feriados/bloqueios de agenda por clínica.
- Modelo de cobrança do próprio sistema para as clínicas (SaaS: mensalidade, comissão por transação, etc.) — caso aplicável.
- Estratégia de containerização (Docker Compose para API + banco? Orquestração futura?) — a ser detalhada quando essa etapa for priorizada.

---

*Documento de requisitos — a definição da arquitetura técnica e implementação do código será tratada em um prompt específico posterior.*
