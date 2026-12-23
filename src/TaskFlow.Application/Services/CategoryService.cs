using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Services;

public sealed class CategoryService(ICategoryRepository repository, ITaskRepository taskRepository)
{
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var categories = await repository.GetAllAsync(cancellationToken);

        return categories
            .Select(category => new CategoryResponse(category.Id, category.Name))
            .ToList();
    }

    public async Task<CategoryResponse> CreateAsync(
        CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = new Category(request.Name);

        if (await repository.ExistsByNameAsync(category.Name, null, cancellationToken))
        {
            throw new InvalidOperationException("Já existe uma categoria com esse nome. ");
        }

        await repository.AddAsync(category, cancellationToken);

        return new CategoryResponse(category.Id, category.Name);
    }

    public async Task<CategoryResponse?> UpdateAsync(
        int id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            return null;
        }

        var newName = request.Name.Trim();

        if (await repository.ExistsByNameAsync(newName, id, cancellationToken))
        {
            throw new InvalidOperationException("Já existe uma categoria com esse nome. ");
        }
        category.Rename(newName);

        await repository.SaveChangesAsync(cancellationToken);
        return new CategoryResponse(category.Id, category.Name);
    }
    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);

        if (category is null)
        {
            return false;
        }

        if (await taskRepository.ExistsByCategoryIdAsync(id, cancellationToken))
        {
            throw new InvalidOperationException("Não é possível excluir uma categoria que possui tarefas. ");
        }

        await repository.RemoveAsync(category, cancellationToken);

        return true;

    }
}