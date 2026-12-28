using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Tests.Application;

public sealed class CategoryServiceTests
{
    [Fact]
    public async Task CreateAsync_saves_category_and_returns_response()
    {
        // Preparar
        var repository = new FakeCategoryRepository();
        var service = new CategoryService(repository, new FakeTaskRepository());

        // Agir
        var response = await service.CreateAsync(
            new CreateCategoryRequest("  Estudos  "),
            CancellationToken.None);

        // Conferir: o nome volta sem os espaços das pontas (trim da entidade)
        Assert.Equal("Estudos", response.Name);
        Assert.Single(repository.Stored);
    }

    [Fact]
    public async Task CreateAsync_rejects_duplicate_name()
    {
        // Preparar: já existe uma categoria "Estudos"
        var repository = new FakeCategoryRepository();
        repository.Seed(1, new Category("Estudos"));
        var service = new CategoryService(repository, new FakeTaskRepository());

        // Agir e conferir: criar outra com o mesmo nome lança a exceção da regra
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateAsync(
                new CreateCategoryRequest("Estudos"),
                CancellationToken.None));

        Assert.Contains("Já existe uma categoria com esse nome", exception.Message);
        Assert.Single(repository.Stored);
    }

    [Fact]
    public async Task GetAllAsync_returns_all_categories()
    {
        // Preparar
        var repository = new FakeCategoryRepository();
        repository.Seed(1, new Category("Estudos"));
        repository.Seed(2, new Category("Faculdade"));
        var service = new CategoryService(repository, new FakeTaskRepository());

        // Agir
        var response = await service.GetAllAsync(CancellationToken.None);

        // Conferir: voltam os dois nomes, na ordem em que foram guardados
        Assert.Equal(
            new[] { "Estudos", "Faculdade" },
            response.Select(category => category.Name));
    }

    [Fact]
    public async Task UpdateAsync_renames_category()
    {
        // Preparar
        var repository = new FakeCategoryRepository();
        repository.Seed(1, new Category("Estudos"));
        var service = new CategoryService(repository, new FakeTaskRepository());

        // Agir
        var response = await service.UpdateAsync(
            1,
            new UpdateCategoryRequest("Faculdade"),
            CancellationToken.None);

        // Conferir
        Assert.NotNull(response);
        Assert.Equal("Faculdade", response.Name);
    }

    [Fact]
    public async Task UpdateAsync_allows_keeping_the_same_name()
    {
        // Preparar: renomear para o nome que ela já tem não é duplicidade,
        // porque a checagem ignora a própria categoria (o excludingId)
        var repository = new FakeCategoryRepository();
        repository.Seed(1, new Category("Estudos"));
        var service = new CategoryService(repository, new FakeTaskRepository());

        // Agir
        var response = await service.UpdateAsync(
            1,
            new UpdateCategoryRequest("Estudos"),
            CancellationToken.None);

        // Conferir
        Assert.NotNull(response);
        Assert.Equal("Estudos", response.Name);
    }

    [Fact]
    public async Task UpdateAsync_rejects_name_of_another_category()
    {
        // Preparar: duas categorias, e a primeira tenta pegar o nome da segunda
        var repository = new FakeCategoryRepository();
        repository.Seed(1, new Category("Estudos"));
        repository.Seed(2, new Category("Faculdade"));
        var service = new CategoryService(repository, new FakeTaskRepository());

        // Agir e conferir
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UpdateAsync(
                1,
                new UpdateCategoryRequest("Faculdade"),
                CancellationToken.None));

        // O nome original continua lá, intacto
        var categories = await service.GetAllAsync(CancellationToken.None);
        Assert.Contains(categories, category => category.Name == "Estudos");
    }

    [Fact]
    public async Task UpdateAsync_returns_null_when_category_does_not_exist()
    {
        // Preparar: repositório vazio, id 99 não existe
        var repository = new FakeCategoryRepository();
        var service = new CategoryService(repository, new FakeTaskRepository());

        // Agir
        var response = await service.UpdateAsync(
            99,
            new UpdateCategoryRequest("Faculdade"),
            CancellationToken.None);

        // Conferir: null é o sinal que o controller traduz em 404
        Assert.Null(response);
    }

    [Fact]
    public async Task DeleteAsync_removes_category()
    {
        // Preparar
        var repository = new FakeCategoryRepository();
        repository.Seed(1, new Category("Estudos"));
        var service = new CategoryService(repository, new FakeTaskRepository());

        // Agir
        var deleted = await service.DeleteAsync(1, CancellationToken.None);

        // Conferir
        Assert.True(deleted);
        Assert.Empty(repository.Stored);
    }

    [Fact]
    public async Task DeleteAsync_returns_false_when_category_does_not_exist()
    {
        // Preparar: repositório vazio
        var repository = new FakeCategoryRepository();
        var service = new CategoryService(repository, new FakeTaskRepository());

        // Agir
        var deleted = await service.DeleteAsync(99, CancellationToken.None);

        // Conferir: false é o sinal que o controller traduz em 404
        Assert.False(deleted);
    }

    [Fact]
    public async Task DeleteAsync_rejects_category_with_tasks()
    {
        // Preparar: categoria existe e tem tarefa dentro
        var repository = new FakeCategoryRepository();
        repository.Seed(1, new Category("Estudos"));
        var taskRepository = new FakeTaskRepository();
        taskRepository.SeedTaskInCategory(1);
        var service = new CategoryService(repository, taskRepository);

        // Agir e conferir: excluir lança a exceção da regra
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteAsync(1, CancellationToken.None));

        Assert.Contains("possui tarefas", exception.Message);

        // E a categoria continua lá, nada foi apagado
        Assert.Single(repository.Stored);
    }

    // Repositório falso: cumpre o mesmo contrato ICategoryRepository,
    // mas guarda as categorias num Dictionary na memória, sem banco.
    private sealed class FakeCategoryRepository : ICategoryRepository
    {
        private readonly Dictionary<int, Category> _categories = new();
        private int _nextId = 1;

        public IReadOnlyCollection<Category> Stored => _categories.Values;

        // Coloca uma categoria "já existente" antes do teste começar,
        // como se ela já estivesse salva no banco com aquele id.
        public void Seed(int id, Category category)
        {
            _categories[id] = category;
            _nextId = Math.Max(_nextId, id + 1);
        }

        public Task<IReadOnlyList<Category>> GetAllAsync(
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Category>>(_categories.Values.ToList());

        public Task<Category?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken) =>
            Task.FromResult(_categories.GetValueOrDefault(id));

        public Task<bool> ExistsByNameAsync(
            string name,
            int? excludingId,
            CancellationToken cancellationToken) =>
            Task.FromResult(_categories.Any(pair =>
                pair.Key != excludingId &&
                string.Equals(pair.Value.Name, name, StringComparison.OrdinalIgnoreCase)));

        public Task AddAsync(Category category, CancellationToken cancellationToken)
        {
            _categories[_nextId] = category;
            _nextId++;
            return Task.CompletedTask;
        }

        public Task RemoveAsync(Category category, CancellationToken cancellationToken)
        {
            foreach (var pair in _categories)
            {
                if (ReferenceEquals(pair.Value, category))
                {
                    _categories.Remove(pair.Key);
                    break;
                }
            }

            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }

    // Repositório de tarefas falso: para os testes de categoria, só importa
    // responder se existe tarefa numa categoria. O resto devolve vazio.
    private sealed class FakeTaskRepository : ITaskRepository
    {
        private readonly HashSet<int> _categoryIdsWithTasks = new();

        // Marca uma categoria como "tem tarefa dentro"
        public void SeedTaskInCategory(int categoryId) =>
            _categoryIdsWithTasks.Add(categoryId);

        public Task<bool> ExistsByCategoryIdAsync(
            int categoryId,
            CancellationToken cancellationToken) =>
            Task.FromResult(_categoryIdsWithTasks.Contains(categoryId));

        public Task<IReadOnlyList<TaskItem>> GetAllAsync(
            CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<TaskItem>>(new List<TaskItem>());

        public Task<(IReadOnlyList<TaskItem> Items, int TotalItems)> QueryAsync(
            TaskQueryRequest query,
            CancellationToken cancellationToken) =>
            Task.FromResult<(IReadOnlyList<TaskItem>, int)>(
                (new List<TaskItem>(), 0));

        public Task<DashboardSummaryResponse> GetDashboardSummaryAsync(
            DateOnly today,
            CancellationToken cancellationToken) =>
            Task.FromResult(new DashboardSummaryResponse(0, 0, 0, 0, 0, 0));

        public Task<TaskItem?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken) =>
            Task.FromResult<TaskItem?>(null);

        public Task AddAsync(TaskItem task, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task RemoveAsync(TaskItem task, CancellationToken cancellationToken) =>
            Task.CompletedTask;

        public Task SaveChangesAsync(CancellationToken cancellationToken) =>
            Task.CompletedTask;
    }
}