using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Services;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Tests.Application;

public sealed class TaskServiceTests
{
    [Fact]
    public async Task CreateAsync_saves_task_as_pending()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir
        var response = await service.CreateAsync(
            new CreateTaskRequest(
                "Estudar EF Core",
                null,
                TaskPriority.High,
                TaskState.Pending,
                new DateOnly(2026, 12, 25),
                null),
            CancellationToken.None);

        // Conferir
        Assert.Equal("Estudar EF Core", response.Title);
        Assert.Equal(TaskPriority.High, response.Priority);
        Assert.Equal(TaskState.Pending, response.Status);
        Assert.Null(response.CompletedAtUtc);
        Assert.Single(repository.Stored);
    }

    [Fact]
    public async Task CreateAsync_with_completed_status_sets_completed_date()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir: criar já concluída
        var response = await service.CreateAsync(
            new CreateTaskRequest(
                "Tarefa pronta",
                null,
                TaskPriority.Medium,
                TaskState.Completed,
                null,
                null),
            CancellationToken.None);

        // Conferir: status concluído e data de conclusão preenchida
        Assert.Equal(TaskState.Completed, response.Status);
        Assert.NotNull(response.CompletedAtUtc);
    }

    [Fact]
    public async Task CreateAsync_rejects_nonexistent_category()
    {
        // Preparar: nenhuma categoria existe no repositório falso
        var repository = new FakeTaskRepository();
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir e conferir: categoria 999 não existe, o serviço recusa
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(
                new CreateTaskRequest(
                    "Tarefa teste",
                    null,
                    TaskPriority.Medium,
                    TaskState.Pending,
                    null,
                    999),
                CancellationToken.None));

        Assert.Contains("categoria informada não existe", exception.Message);
        Assert.Empty(repository.Stored);
    }

    [Fact]
    public async Task CreateAsync_accepts_existing_category()
    {
        // Preparar: a categoria 1 existe
        var repository = new FakeTaskRepository();
        var categoryRepository = new FakeCategoryRepository();
        categoryRepository.Seed(1);
        var service = new TaskService(repository, categoryRepository);

        // Agir
        var response = await service.CreateAsync(
            new CreateTaskRequest(
                "Tarefa com categoria",
                null,
                TaskPriority.Low,
                TaskState.Pending,
                null,
                1),
            CancellationToken.None);

        // Conferir
        Assert.Equal(1, response.CategoryId);
        Assert.Single(repository.Stored);
    }

    [Fact]
    public async Task GetAllAsync_returns_all_tasks()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        repository.Seed(1, new TaskItem("Primeira tarefa", null, TaskPriority.Low, null, null));
        repository.Seed(2, new TaskItem("Segunda tarefa", null, TaskPriority.High, null, null));
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir
        var response = await service.GetAllAsync(CancellationToken.None);

        // Conferir
        Assert.Equal(2, response.Count);
        Assert.Contains(response, task => task.Title == "Primeira tarefa");
        Assert.Contains(response, task => task.Title == "Segunda tarefa");
    }

    [Fact]
    public async Task GetByIdAsync_returns_null_when_task_does_not_exist()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir
        var response = await service.GetByIdAsync(99, CancellationToken.None);

        // Conferir: null é o sinal que o controller traduz em 404
        Assert.Null(response);
    }

    [Fact]
    public async Task UpdateAsync_changes_details_and_status()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        repository.Seed(1, new TaskItem("Título antigo", null, TaskPriority.Low, null, null));
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir: editar e colocar em andamento
        var response = await service.UpdateAsync(
            1,
            new UpdateTaskRequest(
                "Título novo",
                "Uma descrição",
                TaskPriority.High,
                TaskState.InProgress,
                null,
                null),
            CancellationToken.None);

        // Conferir
        Assert.NotNull(response);
        Assert.Equal("Título novo", response.Title);
        Assert.Equal("Uma descrição", response.Description);
        Assert.Equal(TaskPriority.High, response.Priority);
        Assert.Equal(TaskState.InProgress, response.Status);
        Assert.Null(response.CompletedAtUtc);
    }

    [Fact]
    public async Task UpdateAsync_returns_null_when_task_does_not_exist()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir
        var response = await service.UpdateAsync(
            99,
            new UpdateTaskRequest(
                "Título qualquer",
                null,
                TaskPriority.Medium,
                TaskState.Pending,
                null,
                null),
            CancellationToken.None);

        // Conferir
        Assert.Null(response);
    }

    [Fact]
    public async Task DeleteAsync_removes_task()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        repository.Seed(1, new TaskItem("Tarefa para excluir", null, TaskPriority.Medium, null, null));
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir
        var deleted = await service.DeleteAsync(1, CancellationToken.None);

        // Conferir
        Assert.True(deleted);
        Assert.Empty(repository.Stored);
    }

    [Fact]
    public async Task DeleteAsync_returns_false_when_task_does_not_exist()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir
        var deleted = await service.DeleteAsync(99, CancellationToken.None);

        // Conferir: false é o sinal que o controller traduz em 404
        Assert.False(deleted);
    }

    [Fact]
    public async Task CompleteAsync_marks_task_as_completed()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        repository.Seed(1, new TaskItem("Tarefa pendente", null, TaskPriority.Medium, null, null));
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir
        var response = await service.CompleteAsync(1, CancellationToken.None);

        // Conferir
        Assert.NotNull(response);
        Assert.Equal(TaskState.Completed, response.Status);
        Assert.NotNull(response.CompletedAtUtc);
    }

    [Fact]
    public async Task ReopenAsync_clears_completed_date()
    {
        // Preparar: tarefa já concluída
        var repository = new FakeTaskRepository();
        var task = new TaskItem("Tarefa concluída", null, TaskPriority.Medium, null, null);
        task.Complete();
        repository.Seed(1, task);
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir
        var response = await service.ReopenAsync(1, CancellationToken.None);

        // Conferir: volta pra pendente e a data de conclusão some
        Assert.NotNull(response);
        Assert.Equal(TaskState.Pending, response.Status);
        Assert.Null(response.CompletedAtUtc);
    }

    [Fact]
    public async Task QueryAsync_filters_by_search_text()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        repository.Seed(1, new TaskItem("Estudar EF Core", null, TaskPriority.High, null, null));
        repository.Seed(2, new TaskItem("Comprar café", null, TaskPriority.Low, null, null));
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir: buscar por "estudar", sem ligar pra maiúscula
        var response = await service.QueryAsync(
            new TaskQueryRequest { Search = "estudar" },
            CancellationToken.None);

        // Conferir: só a tarefa que combina com a busca
        Assert.Equal(1, response.TotalItems);
        Assert.Single(response.Items);
        Assert.Equal("Estudar EF Core", response.Items[0].Title);
    }

    [Fact]
    public async Task QueryAsync_paginates_and_counts_total()
    {
        // Preparar: três tarefas
        var repository = new FakeTaskRepository();
        repository.Seed(1, new TaskItem("Primeira tarefa", null, TaskPriority.Low, null, null));
        repository.Seed(2, new TaskItem("Segunda tarefa", null, TaskPriority.Low, null, null));
        repository.Seed(3, new TaskItem("Terceira tarefa", null, TaskPriority.Low, null, null));
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir: página 2, duas por página
        var response = await service.QueryAsync(
            new TaskQueryRequest { Page = 2, PageSize = 2 },
            CancellationToken.None);

        // Conferir: sobra 1 item na página 2, mas o total é 3 em 2 páginas
        Assert.Single(response.Items);
        Assert.Equal(3, response.TotalItems);
        Assert.Equal(2, response.TotalPages);
        Assert.Equal(2, response.Page);
    }

    [Fact]
    public async Task QueryAsync_fixes_invalid_pagination()
    {
        // Preparar
        var repository = new FakeTaskRepository();
        repository.Seed(1, new TaskItem("Tarefa qualquer", null, TaskPriority.Medium, null, null));
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir: página inválida e tamanho acima do teto
        var response = await service.QueryAsync(
            new TaskQueryRequest { Page = 0, PageSize = 500 },
            CancellationToken.None);

        // Conferir: página vira 1 e tamanho é cortado pra 100
        Assert.Equal(1, response.Page);
        Assert.Equal(100, response.PageSize);
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_counts_tasks_by_status_and_due_date()
    {
        // Preparar: quatro tarefas, uma de cada situação
        var today = DateOnly.FromDateTime(DateTime.Now);
        var repository = new FakeTaskRepository();

        // Pendente e vencida ontem: conta como atrasada
        repository.Seed(1, new TaskItem(
            "Tarefa atrasada", null, TaskPriority.High, today.AddDays(-1), null));

        // Em andamento, vencendo em 3 dias: conta como vencendo em breve
        var inProgress = new TaskItem(
            "Tarefa em andamento", null, TaskPriority.Medium, today.AddDays(3), null);
        inProgress.Start();
        repository.Seed(2, inProgress);

        // Concluída, mesmo vencida há 5 dias: não conta como atrasada
        var completed = new TaskItem(
            "Tarefa concluída", null, TaskPriority.Low, today.AddDays(-5), null);
        completed.Complete();
        repository.Seed(3, completed);

        // Pendente sem vencimento: só entra no total e nas pendentes
        repository.Seed(4, new TaskItem(
            "Tarefa sem prazo", null, TaskPriority.Medium, null, null));

        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir
        var response = await service.GetDashboardSummaryAsync(CancellationToken.None);

        // Conferir
        Assert.Equal(4, response.TotalTasks);
        Assert.Equal(2, response.PendingTasks);
        Assert.Equal(1, response.InProgressTasks);
        Assert.Equal(1, response.CompletedTasks);
        Assert.Equal(1, response.OverdueTasks);
        Assert.Equal(1, response.DueSoonTasks);
    }

    [Fact]
    public async Task GetDashboardSummaryAsync_returns_zeros_when_there_are_no_tasks()
    {
        // Preparar: nenhuma tarefa
        var repository = new FakeTaskRepository();
        var service = new TaskService(repository, new FakeCategoryRepository());

        // Agir
        var response = await service.GetDashboardSummaryAsync(CancellationToken.None);

        // Conferir
        Assert.Equal(0, response.TotalTasks);
        Assert.Equal(0, response.PendingTasks);
        Assert.Equal(0, response.InProgressTasks);
        Assert.Equal(0, response.CompletedTasks);
        Assert.Equal(0, response.OverdueTasks);
        Assert.Equal(0, response.DueSoonTasks);
    }

    // Repositório de tarefas falso: guarda as tarefas num Dictionary
    // na memória, sem banco, igual ao falso de categorias.
    private sealed class FakeTaskRepository : ITaskRepository
    {
        private readonly Dictionary<int, TaskItem> _tasks = new();
        private int _nextId = 1;

        public IReadOnlyCollection<TaskItem> Stored => _tasks.Values;

        public void Seed(int id, TaskItem task)
        {
            _tasks[id] = task;
            _nextId = Math.Max(_nextId, id + 1);
        }

        public Task<IReadOnlyList<TaskItem>> GetAllAsync(
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<TaskItem>>(_tasks.Values.ToList());

        public Task<(IReadOnlyList<TaskItem> Items, int TotalItems)> QueryAsync(
            TaskQueryRequest query,
            CancellationToken cancellationToken)
        {
            IEnumerable<TaskItem> tasks = _tasks.Values;

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();

                tasks = tasks.Where(task =>
                    task.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    (task.Description != null &&
                     task.Description.Contains(search, StringComparison.OrdinalIgnoreCase)));
            }

            if (query.Status.HasValue)
            {
                tasks = tasks.Where(task => task.Status == query.Status.Value);
            }

            if (query.Priority.HasValue)
            {
                tasks = tasks.Where(task => task.Priority == query.Priority.Value);
            }

            if (query.CategoryId.HasValue)
            {
                tasks = tasks.Where(task => task.CategoryId == query.CategoryId);
            }

            if (query.DueFrom.HasValue)
            {
                tasks = tasks.Where(task =>
                    task.DueDate.HasValue && task.DueDate.Value >= query.DueFrom.Value);
            }

            if (query.DueTo.HasValue)
            {
                tasks = tasks.Where(task =>
                    task.DueDate.HasValue && task.DueDate.Value <= query.DueTo.Value);
            }

            var totalItems = tasks.Count();

            var descending = string.Equals(
                query.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

            var ascending = string.Equals(
                query.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);

            tasks = query.SortBy?.ToLowerInvariant() switch
            {
                "title" => descending
                    ? tasks.OrderByDescending(task => task.Title)
                    : tasks.OrderBy(task => task.Title),
                "priority" => descending
                    ? tasks.OrderByDescending(task => task.Priority)
                    : tasks.OrderBy(task => task.Priority),
                "duedate" => descending
                    ? tasks.OrderByDescending(task => task.DueDate)
                    : tasks.OrderBy(task => task.DueDate),
                _ => ascending
                    ? tasks.OrderBy(task => task.CreatedAtUtc)
                    : tasks.OrderByDescending(task => task.CreatedAtUtc),
            };

            var items = tasks
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            return Task.FromResult<(IReadOnlyList<TaskItem>, int)>((items, totalItems));
        }

        public Task<DashboardSummaryResponse> GetDashboardSummaryAsync(
            DateOnly today,
            CancellationToken cancellationToken)
        {
            var dueSoonLimit = today.AddDays(7);

            var summary = new DashboardSummaryResponse(
                _tasks.Values.Count(),
                _tasks.Values.Count(task => task.Status == TaskState.Pending),
                _tasks.Values.Count(task => task.Status == TaskState.InProgress),
                _tasks.Values.Count(task => task.Status == TaskState.Completed),
                _tasks.Values.Count(task =>
                    task.Status != TaskState.Completed &&
                    task.DueDate.HasValue &&
                    task.DueDate.Value < today),
                _tasks.Values.Count(task =>
                    task.Status != TaskState.Completed &&
                    task.DueDate.HasValue &&
                    task.DueDate.Value >= today &&
                    task.DueDate.Value <= dueSoonLimit));

            return Task.FromResult(summary);
        }

        public Task<TaskItem?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken) =>
            Task.FromResult(_tasks.GetValueOrDefault(id));

        public Task<bool> ExistsByCategoryIdAsync(
            int categoryId,
            CancellationToken cancellationToken) =>
            Task.FromResult(_tasks.Values.Any(task => task.CategoryId == categoryId));

        public Task AddAsync(TaskItem task, CancellationToken cancellationToken)
        {
            _tasks[_nextId] = task;
            _nextId++;
            return Task.CompletedTask;
        }

        public Task RemoveAsync(TaskItem task, CancellationToken cancellationToken)
        {
            foreach (var pair in _tasks)
            {
                if (ReferenceEquals(pair.Value, task))
                {
                    _tasks.Remove(pair.Key);
                    break;
                }
            }

            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }

    // Repositório de categorias falso: para os testes de tarefa, só importa
    // dizer se a categoria existe. O Seed marca um id como existente.
    private sealed class FakeCategoryRepository : ICategoryRepository
    {
        private readonly HashSet<int> _existingIds = new();

        public void Seed(int id) => _existingIds.Add(id);

        public Task<Category?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken) =>
            Task.FromResult<Category?>(
                _existingIds.Contains(id) ? new Category("Estudos") : null);

        public Task<IReadOnlyList<Category>> GetAllAsync(
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Category>>(new List<Category>());

        public Task<bool> ExistsByNameAsync(
            string name,
            int? excludingId,
            CancellationToken cancellationToken) =>
            Task.FromResult(false);

        public Task AddAsync(Category category, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task RemoveAsync(Category category, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task SaveChangesAsync(CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }
}