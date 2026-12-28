namespace TaskFlow.Application.DTOs;

public sealed record DashboardSummaryResponse(
    int TotalTasks,
    int PendingTasks,
    int InProgressTasks,
    int CompletedTasks,
    int OverdueTasks,
    int DueSoonTasks);