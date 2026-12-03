# Caderneta — Levantamento de Requisitos

**Projeto:** Caderneta  
**Tipo:** API REST para gerenciamento de crediário  
**Público-alvo:** Pequenos comércios que trabalham com vendas no fiado  
**Status:** Levantamento inicial  
**Objetivo:** Substituir o controle manual de dívidas realizado em cadernos por um sistema digital.

---

## 1. Visão geral do projeto

O Caderneta é uma API REST desenvolvida para auxiliar pequenos comerciantes no gerenciamento de vendas realizadas no fiado.

Atualmente, muitos estabelecimentos registram compras e pagamentos manualmente, o que pode ocasionar perda de informações, dificuldade para acompanhar dívidas, esquecimento de cobranças e falta de controle sobre os valores a receber.

O sistema deverá permitir o cadastro de clientes, gerenciamento de limites de crédito, registro de compras e pagamentos, acompanhamento de dívidas e controle de acesso por diferentes perfis de usuários.

## 2. Objetivos do sistema

- Digitalizar o controle de crediário do estabelecimento.
- Facilitar o acompanhamento das dívidas dos clientes.
- Controlar os limites de crédito individualmente.
- Identificar clientes com pagamentos em atraso.
- Evitar novas vendas para clientes com crédito bloqueado.
- Garantir que funcionários não possam excluir registros financeiros.
- Manter um histórico das movimentações financeiras.

## 3. Atores do sistema

### 3.1 Dono

Responsável pelo gerenciamento do estabelecimento.

Permissões:
- Cadastrar, consultar e editar clientes.
- Definir e alterar limites de crédito.
- Registrar compras no fiado.
- Registrar pagamentos.
- Consultar dívidas e clientes inadimplentes.
- Consultar histórico de movimentações.
- Gerenciar usuários.
- Excluir ou cancelar registros financeiros, respeitando as regras de auditoria.

### 3.2 Funcionário

Responsável por realizar operações cotidianas do estabelecimento.

Permissões:
- Consultar clientes.
- Consultar saldo devedor.
- Registrar compras no fiado.
- Registrar pagamentos.
- Consultar situação do crédito.

Restrições:
- Não pode excluir dívidas ou movimentações financeiras.
- Não pode alterar limites de crédito.
- Não pode gerenciar usuários.
- Não pode alterar permissões de acesso.

## 4. Requisitos funcionais (RF)

### RF01 — Cadastro de clientes

O sistema deve permitir cadastrar clientes com as seguintes informações:

- Nome completo.
- Telefone.
- CPF (opcional, conforme necessidade do estabelecimento).
- Limite de crédito.
- Data de cadastro.

### RF02 — Consulta de clientes

O sistema deve permitir listar e consultar clientes cadastrados, apresentando:

- Nome.
- Telefone.
- Limite de crédito.
- Saldo devedor atual.
- Crédito disponível.
- Situação do crédito.

### RF03 — Edição de clientes

O sistema deve permitir que o dono atualize os dados cadastrais dos clientes e seus limites de crédito.

### RF04 — Registro de compras no fiado

O sistema deve permitir registrar compras realizadas pelos clientes.

Cada compra deve possuir:

- Cliente relacionado.
- Valor da compra.
- Data e horário.
- Usuário responsável pelo registro.
- Descrição da compra (opcional).

### RF05 — Registro de pagamentos

O sistema deve permitir registrar pagamentos realizados pelos clientes.

O pagamento poderá ser:

- Total: quitação de toda a dívida.
- Parcial: pagamento de apenas uma parte da dívida.

Cada pagamento deverá registrar o valor, a data e o usuário responsável.

### RF06 — Consulta de saldo devedor

O sistema deve calcular automaticamente o saldo devedor de cada cliente considerando suas compras e pagamentos registrados.

**Fórmula:**

`Saldo devedor = Total de compras - Total de pagamentos`

### RF07 — Identificação de clientes inadimplentes

O sistema deve disponibilizar uma consulta dos clientes que possuem dívidas com atraso superior a 30 dias.

### RF08 — Controle automático de limite de crédito

O sistema deve impedir novas compras quando o valor da operação ultrapassar o limite de crédito disponível do cliente.

### RF09 — Bloqueio por atraso

O sistema deve bloquear novas compras quando o cliente possuir uma dívida vencida há mais de 30 dias.

### RF10 — Autenticação de usuários

O sistema deve possuir autenticação por login e senha.

### RF11 — Controle de permissões

O sistema deve possuir dois perfis de acesso:

- Dono.
- Funcionário.

Cada perfil deverá possuir permissões específicas para realizar operações no sistema.

### RF12 — Histórico financeiro

O sistema deve manter o histórico de compras e pagamentos de cada cliente.

O histórico deverá apresentar:

- Tipo de movimentação.
- Valor.
- Data e horário.
- Usuário responsável.
- Saldo resultante da operação.

---

## 5. Regras de negócio (RN)

### RN01 — Limite de crédito

Cada cliente deve possuir um limite de crédito individual.

### RN02 — Crédito disponível

O crédito disponível será calculado pela diferença entre o limite de crédito e o saldo devedor.

`Crédito disponível = Limite de crédito - Saldo devedor`

### RN03 — Bloqueio por limite

Uma compra não poderá ser registrada caso ultrapasse o limite de crédito disponível.

### RN04 — Bloqueio por atraso

Clientes com dívidas vencidas há mais de 30 dias não poderão realizar novas compras no fiado.

### RN05 — Pagamento parcial

O cliente poderá realizar pagamentos inferiores ao saldo devedor total.

### RN06 — Pagamento total

Quando o pagamento corresponder ao saldo devedor, a dívida deverá ser considerada quitada.

### RN07 — Integridade financeira

O sistema não poderá permitir pagamentos superiores à dívida existente.

### RN08 — Proteção de registros

Funcionários não poderão excluir compras, pagamentos ou dívidas.

### RN09 — Atualização automática

Toda compra ou pagamento registrado deverá atualizar automaticamente o saldo devedor do cliente.

### RN10 — Rastreabilidade

Toda movimentação financeira deverá identificar o usuário responsável pelo registro.

### RN11 — Bloqueio não impede pagamento

Clientes bloqueados poderão continuar realizando pagamentos para regularizar suas dívidas.

### RN12 — Liberação de crédito

Após a regularização da dívida e desde que não existam outros critérios de bloqueio, o cliente poderá voltar a realizar compras dentro do limite disponível.

---

## 6. Requisitos não funcionais (RNF)

### RNF01 — Arquitetura

O sistema deverá ser desenvolvido como uma API REST.

### RNF02 — Segurança

As senhas dos usuários deverão ser armazenadas utilizando algoritmo seguro de hash.

### RNF03 — Autorização

As operações deverão verificar as permissões do usuário autenticado.

### RNF04 — Persistência

Os dados deverão ser armazenados em banco de dados relacional.

### RNF05 — Integridade dos dados

As operações financeiras deverão utilizar transações no banco de dados para evitar inconsistências.

### RNF06 — Validação

Os dados recebidos pela API deverão ser validados antes de serem processados.

### RNF07 — Manutenibilidade

O código deverá possuir separação de responsabilidades entre as camadas da aplicação.

### RNF08 — Documentação

A API deverá possuir documentação dos endpoints, parâmetros, respostas e códigos HTTP.

---

## 7. Entidades principais

| Entidade | Responsabilidade |
|---|---|
| User | Armazenar os usuários do sistema |
| Role | Definir os perfis de acesso |
| Customer | Armazenar os dados dos clientes |
| Purchase | Registrar compras no fiado |
| Payment | Registrar pagamentos |
| FinancialTransaction | Representar o histórico financeiro |

**Observação:** A entidade FinancialTransaction poderá ser utilizada para centralizar o histórico de movimentações, caso essa abordagem seja escolhida na modelagem.

---

## 8. Fluxos principais

### 8.1 Registrar uma compra

1. Usuário realiza login.
2. Usuário seleciona um cliente.
3. Sistema consulta o saldo devedor e o limite de crédito.
4. Sistema verifica se existe atraso superior a 30 dias.
5. Sistema verifica se a compra ultrapassa o limite disponível.
6. Caso aprovado, registra a compra.
7. Atualiza o saldo devedor.
8. Registra o responsável pela operação.

### 8.2 Registrar um pagamento

1. Usuário realiza login.
2. Usuário seleciona um cliente.
3. Sistema consulta a dívida atual.
4. Usuário informa o valor recebido.
5. Sistema valida o pagamento.
6. Registra o pagamento.
7. Atualiza o saldo devedor.
8. Atualiza a situação do crédito, quando aplicável.

### 8.3 Consultar inadimplentes

1. Usuário acessa a consulta de clientes em atraso.
2. Sistema verifica as datas de vencimento das dívidas.
3. Sistema identifica clientes com parcelas vencidas há mais de 30 dias.
4. Sistema apresenta os clientes encontrados.

---

## 9. Escopo do MVP

A primeira versão deverá contemplar:

- [ ] Cadastro e consulta de clientes.
- [ ] Edição de dados dos clientes.
- [ ] Definição de limite de crédito.
- [ ] Registro de compras no fiado.
- [ ] Registro de pagamentos parciais e totais.
- [ ] Cálculo automático do saldo devedor.
- [ ] Consulta de clientes inadimplentes.
- [ ] Bloqueio automático por limite de crédito.
- [ ] Bloqueio automático por atraso superior a 30 dias.
- [ ] Autenticação de usuários.
- [ ] Perfis de dono e funcionário.
- [ ] Controle de permissões.
- [ ] Histórico de movimentações financeiras.

## 10. Fora do escopo inicial

Funcionalidades que não serão priorizadas na primeira versão:

- Integração com WhatsApp para cobranças.
- Envio automático de notificações.
- Emissão de boletos.
- Integração com bancos e pagamentos online.
- Aplicativo mobile.
- Controle de estoque.
- Emissão de notas fiscais.
- Relatórios financeiros avançados.

Essas funcionalidades poderão ser avaliadas em versões futuras.

## 11. Critérios de aceite

O MVP será considerado funcional quando:

- Um comerciante conseguir cadastrar clientes.
- Cada cliente possuir um limite de crédito individual.
- Compras e pagamentos forem registrados corretamente.
- O saldo devedor for atualizado automaticamente.
- O sistema impedir compras que ultrapassem o limite.
- O sistema impedir compras de clientes com atraso superior a 30 dias.
- O sistema identificar clientes inadimplentes.
- Funcionários não conseguirem excluir movimentações financeiras.
- O dono conseguir consultar e gerenciar as informações.
- O histórico financeiro apresentar as movimentações realizadas.

---

## 12. Pontos pendentes de definição

Antes da implementação, algumas decisões precisam ser validadas:

1. **Vencimento:** toda compra terá uma data de vencimento individual ou o cliente terá uma data fixa de pagamento?
2. **Atraso:** os 30 dias serão contados a partir da data da compra ou da data de vencimento?
3. **Pagamento:** quando um cliente tiver várias compras, qual dívida será abatida primeiro?
4. **Cancelamento:** o dono poderá cancelar uma compra ou pagamento? Como ficará o histórico?
5. **Limite:** o dono poderá reduzir o limite de um cliente que já possui dívida superior ao novo limite?
6. **Funcionários:** haverá mais de um funcionário por estabelecimento?
7. **Isolamento:** cada estabelecimento terá seus próprios clientes e usuários?

**Importante:** Essas definições impactam diretamente a modelagem do banco de dados e as regras de negócio. Devem ser resolvidas antes de considerar os requisitos definitivos.

---

**Fim do levantamento inicial de requisitos.**