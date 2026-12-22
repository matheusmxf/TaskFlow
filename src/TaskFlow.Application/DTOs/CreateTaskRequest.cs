using System.ComponentModel.DataAnnotations;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.DTOs;

public sealed record CreateTaskRequest(
    [Required]
    [MinLength(3)]
    [MaxLength(120)]
    string Title,
    [MaxLength(2000)]
    string? Description,
    TaskPriority Priority,
    TaskState Status,
    DateOnly? DueDate,
    int? CategoryId);