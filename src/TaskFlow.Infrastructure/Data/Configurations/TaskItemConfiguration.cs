using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Infrastructure.Data.Configurations;

public sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("Tasks");

        builder.HasKey(task => task.Id);

        builder.Property(task => task.Id)
            .ValueGeneratedOnAdd();

        builder.Property(task => task.Title)
            .IsRequired()
            .HasMaxLength(120);

        builder.Property(task => task.Description)
            .HasMaxLength(2000);

        builder.Property(task => task.Priority)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(task => task.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(task => task.DueDate);

        builder.Property(task => task.CategoryId);

        builder.Property(task => task.CreatedAtUtc)
            .IsRequired();

        builder.Property(task => task.UpdatedAtUtc)
            .IsRequired();

        builder.Property(task => task.CompletedAtUtc);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(task => task.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}