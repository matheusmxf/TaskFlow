using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public sealed class TaskQueryRequest
{
    public string? Search { get; init; }

    public TaskState? Status { get; init; }

    public TaskPriority? Priority { get; init; }

    public int? CategoryId { get; init; }

    public DateOnly? DueFrom { get; init; }

    public DateOnly? DueTo { get; init; }

    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 10;

    public string? SortBy { get; init; }

    public string? SortDirection { get; init; }
}