using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Application.DTOs;

public sealed record CreateCategoryRequest(
    [property: Required]
    [property: MaxLength(60)]
    string Name);