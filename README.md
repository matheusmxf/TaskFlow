# TaskFlow

Gerenciador de tarefas e categorias desenvolvido como projeto de portfólio, com API em ASP.NET Core, front-end em Angular e banco de dados SQL Server.

## Funcionalidades

- Dashboard com total de tarefas, tarefas por status, tarefas atrasadas e tarefas vencendo nos próximos 7 dias
- Criação, edição, exclusão, conclusão e reabertura de tarefas
- Busca e filtros por status, prioridade, categoria e período de vencimento
- Ordenação e paginação da lista de tarefas
- Criação, edição e exclusão de categorias
- Proteção contra exclusão de categoria que possui tarefas vinculadas
- Validações de título, descrição, prioridade, status e categoria

## Tecnologias

### Back-end

- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- xUnit

### Front-end

- Angular 21
- Angular Material
- Tailwind CSS
- TypeScript

## Arquitetura

O back-end está organizado em camadas:

```text
src/
  TaskFlow.Api/             Controllers e configuração da API
  TaskFlow.Application/     Serviços, DTOs e contratos
  TaskFlow.Domain/          Entidades, enums e regras de negócio
  TaskFlow.Infrastructure/  EF Core, banco de dados e repositórios
tests/
  TaskFlow.Tests/           Testes automatizados
frontend/
  taskflow-web/             Aplicação Angular
```

As dependências apontam para dentro: a API usa a camada de aplicação, a infraestrutura implementa os contratos e o domínio concentra as entidades e suas regras. O mapa completo do projeto e os padrões seguidos estão em [docs/development-patterns.md](./docs/development-patterns.md), e a especificação inicial em [PROJECT_CONTEXT.md](./PROJECT_CONTEXT.md).

## Como executar

### Pré-requisitos

- .NET SDK 10
- Node.js e npm
- Um banco SQL Server acessível
- Ferramenta `dotnet-ef`, para aplicar as migrations

### 1. Configurar a conexão com o banco

A connection string não fica no código. Configure-a com user secrets no projeto da API:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<sua-connection-string>" --project src/TaskFlow.Api
```

### 2. Aplicar as migrations

```bash
dotnet ef database update --project src/TaskFlow.Infrastructure --startup-project src/TaskFlow.Api
```

### 3. Executar a API

Em um terminal:

```bash
dotnet run --project src/TaskFlow.Api
```

A API fica disponível em `http://localhost:5291`.

### 4. Executar o front-end

Em outro terminal:

```bash
cd frontend/taskflow-web
npm install
npm start
```

O front-end fica disponível em `http://localhost:4200`.

## Principais endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| GET | `/api/dashboard/summary` | Resumo do dashboard |
| GET | `/api/tasks` | Lista paginada de tarefas, com busca e filtros |
| GET | `/api/tasks/{id}` | Busca uma tarefa pelo id |
| POST | `/api/tasks` | Cria uma tarefa |
| PUT | `/api/tasks/{id}` | Atualiza uma tarefa |
| PATCH | `/api/tasks/{id}/complete` | Conclui uma tarefa |
| PATCH | `/api/tasks/{id}/reopen` | Reabre uma tarefa |
| DELETE | `/api/tasks/{id}` | Exclui uma tarefa |
| GET | `/api/categories` | Lista as categorias |
| POST | `/api/categories` | Cria uma categoria |
| PUT | `/api/categories/{id}` | Atualiza uma categoria |
| DELETE | `/api/categories/{id}` | Exclui uma categoria sem tarefas vinculadas |

## Testes

O projeto tem 27 testes automatizados cobrindo os serviços de aplicação: tarefas, categorias, consulta com filtros e paginação e o resumo do dashboard.

```bash
dotnet test
```

## Capturas de tela

### Dashboard

![Dashboard](docs/screenshots/dashboard.png)

### Tarefas

![Tarefas](docs/screenshots/tarefas.png)

### Categorias

![Categorias](docs/screenshots/categorias.png)

## Autor

Matheus Monteiro Farias
