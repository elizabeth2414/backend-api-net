namespace TaskApp.Application.DTOs;

/// <summary>
/// Data transfer object for task responses
/// </summary>
public class TaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "todo";
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>
/// DTO for creating a new task
/// </summary>
public class CreateTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}

/// <summary>
/// DTO for updating task status
/// </summary>
public class UpdateTaskStatusDto
{
    public string Status { get; set; } = string.Empty;
}

/// <summary>
/// DTO for task statistics
/// </summary>
public class TaskStatsDto
{
    public int Completed { get; set; }
    public int Pending { get; set; }
    public int Deleted { get; set; }
}