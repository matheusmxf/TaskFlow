using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Services;

public sealed class TaskService(
    ITaskRepository repository,
    ICategoryRepository categoryRepository)
{
    public async Task<IReadOnlyList<TaskResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var tasks = await repository.GetAllAsync(cancellationToken);

        return tasks
            .Select(task => ToResponse(task))
            .ToList();
    }

    public async Task<PagedResponse<TaskResponse>> QueryAsync(
        TaskQueryRequest query,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(query.Page, 1);

        var pageSize = query.PageSize < 1
            ? 10
            : Math.Clamp(query.PageSize, 1, 100);

        var normalizedQuery = new TaskQueryRequest
        {
            Search = query.Search,
            Status = query.Status,
            Priority = query.Priority,
            CategoryId = query.CategoryId,
            DueFrom = query.DueFrom,
            DueTo = query.DueTo,
            Page = page,
            PageSize = pageSize,
            SortBy = query.SortBy,
            SortDirection = query.SortDirection,
        };

        var (items, totalItems) = await repository.QueryAsync(
            normalizedQuery, cancellationToken);

        var totalPages = (totalItems + pageSize - 1) / pageSize;

        return new PagedResponse<TaskResponse>(
            items.Select(task => ToResponse(task)).ToList(),
            page,
            pageSize,
            totalItems,
            totalPages);
    }

    public async Task<DashboardSummaryResponse> GetDashboardSummaryAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        return await repository.GetDashboardSummaryAsync(today, cancellationToken);
    }

    public async Task<TaskResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken);

        if (task is null)
        {
            return null;
        }

        return ToResponse(task);
    }

    private static TaskResponse ToResponse(TaskItem task)
    {
        return new TaskResponse(
            task.Id,
            task.Title,
            task.Description,
            task.Priority,
            task.Status,
            task.DueDate,
            task.CategoryId,
            task.CreatedAtUtc,
            task.UpdatedAtUtc,
            task.CompletedAtUtc);
    }

    public async Task<TaskResponse> CreateAsync(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        if (request.CategoryId.HasValue)
        {
            var category = await categoryRepository.GetByIdAsync(
                request.CategoryId.Value, cancellationToken);

            if (category == null)
            {
                throw new ArgumentException("A categoria informada não existe.");
            }
        }

        var task = new TaskItem(request.Title, request.Description, request.Priority, request.DueDate, request.CategoryId);

        if (request.Status == TaskState.Completed)
        {
            task.Complete();
        }
        else if (request.Status == TaskState.InProgress)
        {
            task.Start();
        }

        await repository.AddAsync(task, cancellationToken);

        return ToResponse(task);

    }

    public async Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken);

        if (task is null)
        {
            return null;
        }

        if (request.CategoryId.HasValue)
        {
            var category = await categoryRepository.GetByIdAsync(
                request.CategoryId.Value, cancellationToken);

            if (category == null)
            {
                throw new ArgumentException("A categoria informada não existe.");
            }
        }

        task.UpdateDetails(request.Title, request.Description, request.Priority, request.DueDate, request.CategoryId);

        if (request.Status == TaskState.Completed)
        {
            task.Complete();
        }
        else if (request.Status == TaskState.InProgress)
        {
            task.Start();
        }
        else if (request.Status == TaskState.Pending)
        {
            task.Reopen();
        }

        await repository.SaveChangesAsync(cancellationToken);

        return ToResponse(task);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken);

        if (task == null)
        {
            return false;
        }

        await repository.RemoveAsync(task, cancellationToken);

        return true;

    }

    public async Task<TaskResponse?> CompleteAsync(int id, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken);

        if (task == null)
        {
            return null;
        }

        task.Complete();

        await repository.SaveChangesAsync(cancellationToken);

        return ToResponse(task);
    }

    public async Task<TaskResponse?> ReopenAsync(int id, CancellationToken cancellationToken)
    {
        var task = await repository.GetByIdAsync(id, cancellationToken);

        if (task == null)
        {
            return null;
        }

        task.Reopen();

        await repository.SaveChangesAsync(cancellationToken);

        return ToResponse(task);
    }
}