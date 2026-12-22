using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public sealed record TaskResponse(
    int Id,
    string Title,
    string? Description,
    TaskPriority Priority,
    TaskState Status,
    DateOnly? DueDate,
    int? CategoryId,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    DateTime? CompletedAtUtc);