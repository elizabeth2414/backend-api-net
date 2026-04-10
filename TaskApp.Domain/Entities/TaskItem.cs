namespace TaskApp.Domain.Entities;

/// <summary>
/// Represents a task entity in the domain layer
/// </summary>
public class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Status values: todo | in_progress | done
    public string Status { get; set; } = "todo";

    // Soft delete flag
    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}