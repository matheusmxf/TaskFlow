using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.DTOs;

public sealed record UpdateCategoryRequest(
    [Required]
    [MaxLength(60)]
    string Name);