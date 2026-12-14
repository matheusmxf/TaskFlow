using Microsoft.EntityFrameworkCore;

namespace TaskFlow.Infrastructure.Data;

public sealed class TaskFlowDbContext(
    DbContextOptions<TaskFlowDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskFlowDbContext).Assembly);
    }
}