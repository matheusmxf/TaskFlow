using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.DTOs;

public sealed record UpdateCategoryRequest(
    [property: Required]
    [property: MaxLength(60)]
    string Name);