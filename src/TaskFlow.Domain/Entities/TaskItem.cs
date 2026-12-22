using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public class TaskItem
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public TaskState Status { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public int? CategoryId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    private TaskItem()
    {
    }

    public TaskItem(string title, string? description, TaskPriority priority, DateOnly? dueDate, int? categoryId)
    {
        Title = ValidateTitle(title);
        Description = ValidateDescription(description);
        Priority = priority;
        DueDate = dueDate;
        CategoryId = categoryId;
        Status = TaskState.Pending;
        CreatedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CreatedAtUtc;
    }

    public void UpdateDetails(string title, string? description, TaskPriority priority, DateOnly? dueDate, int? categoryId)
    {
        Title = ValidateTitle(title);
        Description = ValidateDescription(description);
        Priority = priority;
        DueDate = dueDate;
        CategoryId = categoryId;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Complete()
    {
        Status = TaskState.Completed;
        CompletedAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = CompletedAtUtc.Value;
    }

    public void Reopen()
    {
        Status = TaskState.Pending;
        CompletedAtUtc = null;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Start()
    {
        Status = TaskState.InProgress;
        CompletedAtUtc = null;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private static string ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("O título da tarefa é obrigatório. ", nameof(title));
        }

        var trimmedTitle = title.Trim();

        if (trimmedTitle.Length < 3 || trimmedTitle.Length > 120)
        {
            throw new ArgumentException("O título da tarefa deve ter de 3 a 120 caracteres.", nameof(title));
        }

        return trimmedTitle;
    }

    private static string? ValidateDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return null;
        }

        var trimmedDescription = description.Trim();

        if (trimmedDescription.Length > 2000)
        {
            throw new ArgumentException("A descrição da tarefa deve ter no máximo 2000 caracteres. ", nameof(description));
        }

        return trimmedDescription;
    }
}

