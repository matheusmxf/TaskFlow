# TaskFlow — mapa e padrões do projeto

Este documento descreve como o TaskFlow está organizado e os padrões seguidos no código. Ele serve como mapa para entender o repositório e como referência para evoluir o projeto mantendo a mesma organização.

## Visão geral

O TaskFlow é um gerenciador de tarefas e categorias com dashboard, busca, filtros e paginação. A aplicação é dividida em uma API em ASP.NET Core, um front-end em Angular e um banco de dados SQL Server acessado com Entity Framework Core.

Uma funcionalidade atravessa o sistema nesta direção:

```text
Página Angular → serviço Angular → HTTP → controller
  → serviço de aplicação → contrato de repositório
  → repositório / EF Core → SQL Server
```

## Mapa do repositório

```text
src/
  TaskFlow.Domain/          Entidades, enums e regras de negócio
    Entities/               Category e TaskItem
    Enums/                  TaskPriority e TaskState
  TaskFlow.Application/     Casos de uso e contratos
    DTOs/                   Objetos de entrada e saída da API
    Interfaces/             Contratos de repositório
    Services/               CategoryService e TaskService
  TaskFlow.Infrastructure/  Persistência com EF Core
    Data/                   TaskFlowDbContext e configurações de mapeamento
    Migrations/             Migrations do banco de dados
    Repositories/           Implementações dos contratos de repositório
  TaskFlow.Api/             Camada HTTP
    Controllers/            Categories, Tasks e Dashboard
    Program.cs              Composição da aplicação e CORS
tests/
  TaskFlow.Tests/           Testes dos serviços de aplicação
frontend/taskflow-web/
  src/
    index.html              Página casca onde o Angular é montado
    main.ts                 Ponto de entrada que inicializa o Angular
    styles.css              Estilos globais (Tailwind CSS)
    app/
      app.ts / app.html     Moldura da aplicação: cabeçalho e navegação
      app.routes.ts         Mapa de rotas (dashboard, tarefas, categorias)
      app.config.ts         Configuração global (HTTP, roteador)
      features/
        dashboard/          models/, services/ e pages/ do dashboard
        tasks/              models/, services/ e pages/ das tarefas
        categories/         models/, services/ e pages/ das categorias
  tests/                    Testes do front-end
docs/                       Documentação do projeto
```

## Regras gerais

- A solução usa camadas simples, sem CQRS, MediatR ou microsserviços.
- As dependências apontam para dentro: `Domain` não depende das outras camadas; `Application` depende de `Domain`; `Infrastructure` implementa os contratos da `Application`; `Api` compõe as dependências.
- Cada arquivo contém um único tipo público, com o nome do arquivo correspondente ao tipo.
- Controllers apenas traduzem HTTP para chamadas de aplicação: sem regra de negócio e sem consultas EF Core.
- A API usa DTOs próprios de entrada e saída; entidades do domínio nunca são expostas no contrato HTTP.
- Validações de entrada ficam na fronteira da API (DTOs) e as invariantes do domínio ficam nas próprias entidades.
- Segredos e connection strings ficam fora do código, em user secrets e variáveis de ambiente.
- No front-end, cada funcionalidade vive em `features/<nome>/`, separada em `models/` (formato dos dados), `services/` (chamadas HTTP) e `pages/` (tela e interação).

## Domain — modelo e regras

As entidades `Category` e `TaskItem` concentram as regras que precisam valer independentemente da API ou do banco:

- Título de tarefa obrigatório, com trim, entre 3 e 120 caracteres; descrição opcional, até 2.000 caracteres.
- Prioridade e status são enums (`TaskPriority` e `TaskState`), com padrão média e pendente.
- Concluir uma tarefa preenche a data de conclusão; reabrir limpa essa data.
- Propriedades têm setters privados: mudanças de estado acontecem por métodos da entidade (`Start`, `Complete`, `Reopen`, `UpdateDetails`).
- A entidade não conhece HTTP, EF Core nem Angular.

## Application — contratos e casos de uso

A camada de aplicação coordena cada caso de uso:

- `TaskService` e `CategoryService` recebem os contratos de repositório pelo construtor e retornam DTOs.
- Regras de coordenação ficam aqui: por exemplo, excluir uma categoria que possui tarefas é recusado, e criar tarefa com categoria inexistente é inválido.
- A consulta de tarefas recebe busca, filtros, ordenação e paginação, normaliza página e tamanho e devolve um envelope paginado com total de itens e de páginas.
- O resumo do dashboard conta tarefas por status, atrasadas e vencendo nos próximos 7 dias.

## Infrastructure — persistência e mapeamento

- `TaskFlowDbContext` expõe as tabelas de categorias e tarefas.
- O mapeamento de cada entidade fica em uma classe `IEntityTypeConfiguration<T>` própria, em `Data/Configurations/`.
- Os repositórios implementam os contratos da aplicação usando EF Core; consultas com filtros e contagens são traduzidas para SQL.
- Mudanças de esquema entram por migrations versionadas em `Migrations/`.

## API — controllers e composição

- Cada controller define rotas e códigos HTTP e delega o trabalho para a aplicação: `200` para sucesso, `201` para criação, `204` para exclusão, `400` para validação, `404` para não encontrado e `409` para conflito (nome duplicado ou categoria com tarefas).
- O `Program.cs` apenas compõe a aplicação: registra as camadas, o CORS para o front-end local e os controllers, sem lógica de negócio.

## Front-end — Angular

- `index.html`, `main.ts` e `styles.css` são a base do Angular: página casca, inicialização e estilos globais. O código de cada tela fica em `features/`, não nesses arquivos.
- Cada feature segue o mesmo molde: `models/` espelha os DTOs da API, `services/` concentra as chamadas HTTP com `HttpClient` e `pages/` contém o componente da tela (classe com estado e métodos) e seu HTML.
- As páginas tratam os estados de carregando, erro, lista vazia e conteúdo, e recarregam os dados depois de cada ação confirmada pela API.
- Formulários usam `ngModel` com validação alinhada às regras do back-end; exclusões pedem confirmação antes de chamar a API.

## Testes

- Os testes .NET ficam em `tests/TaskFlow.Tests/` e cobrem os serviços de aplicação com repositórios falsos em memória: criação, edição, exclusão, conclusão/reabertura, consulta com filtros e paginação, resumo do dashboard e a recusa de excluir categoria com tarefas.
- Os testes do front-end ficam em `frontend/taskflow-web/tests/`, espelhando os caminhos de `src/app`.
- Testes cobrem comportamento observável, não detalhes internos de implementação.
