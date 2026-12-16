using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.DTOs;

public sealed record CreateCategoryRequest(
    [Required]
    [MaxLength(60)]
    string Name);