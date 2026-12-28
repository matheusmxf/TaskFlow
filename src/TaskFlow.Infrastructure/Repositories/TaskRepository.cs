using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Infrastructure.Data;
using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Infrastructure.Repositories;

public sealed class TaskRepository(TaskFlowDbContext dbContext) : ITaskRepository
{
    public async Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Tasks
            .OrderByDescending(task => task.CreatedAtUtc)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<TaskItem> Items, int TotalItems)> QueryAsync(
        TaskQueryRequest query,
        CancellationToken cancellationToken)
    {
        IQueryable<TaskItem> tasks = dbContext.Tasks.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            tasks = tasks.Where(task =>
                task.Title.Contains(search) ||
                (task.Description != null && task.Description.Contains(search)));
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

        var totalItems = await tasks.CountAsync(cancellationToken);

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

        var items = await tasks
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalItems);
    }

    public async Task<DashboardSummaryResponse> GetDashboardSummaryAsync(
        DateOnly today,
        CancellationToken cancellationToken)
        {
        var totalTasks = await dbContext.Tasks.CountAsync(cancellationToken);

        var pendingTasks = await dbContext.Tasks.CountAsync(
        task => task.Status == TaskState.Pending,
        cancellationToken);

        var inProgressTasks = await dbContext.Tasks.CountAsync(
            task => task.Status == TaskState.InProgress,
            cancellationToken);

        var completedTasks = await dbContext.Tasks.CountAsync(
            task => task.Status == TaskState.Completed,
            cancellationToken);

        var overdueTasks = await dbContext.Tasks.CountAsync(
            task => task.Status != TaskState.Completed &&
            task.DueDate.HasValue &&
            task.DueDate.Value < today,
        cancellationToken);

        var dueSoonLimit = today.AddDays(7);

        var dueSoonTasks = await dbContext.Tasks.CountAsync(
            task => task.Status != TaskState.Completed &&
            task.DueDate.HasValue &&
            task.DueDate.Value >= today &&
            task.DueDate.Value <= dueSoonLimit,
        cancellationToken);

        return new DashboardSummaryResponse(
            totalTasks,
            pendingTasks,
            inProgressTasks,
            completedTasks,
            overdueTasks,
            dueSoonTasks);
        }

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await dbContext.Tasks
            .SingleOrDefaultAsync(task => task.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByCategoryIdAsync(int categoryId, CancellationToken cancellationToken)
    {
        return await dbContext.Tasks
            .AnyAsync(task => task.CategoryId == categoryId, cancellationToken);
    }

    public async Task AddAsync(TaskItem task, CancellationToken cancellationToken)
    {
        await dbContext.Tasks.AddAsync(task, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(TaskItem task, CancellationToken cancellationToken)
    {
        dbContext.Tasks.Remove(task);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}