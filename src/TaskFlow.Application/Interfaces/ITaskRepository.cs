using TaskFlow.Domain.Entities;
using TaskFlow.Application.DTOs;

namespace TaskFlow.Application.Interfaces;

public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken);

    Task<(IReadOnlyList<TaskItem> Items, int TotalItems)> QueryAsync(
    TaskQueryRequest query,
    CancellationToken cancellationToken);

    Task<DashboardSummaryResponse> GetDashboardSummaryAsync(
    DateOnly today,
    CancellationToken cancellationToken);

    Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> ExistsByCategoryIdAsync(int categoryId, CancellationToken cancellationToken);

    Task AddAsync(TaskItem task, CancellationToken cancellationToken);

    Task RemoveAsync(TaskItem task, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}