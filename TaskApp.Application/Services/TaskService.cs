using TaskApp.Application.DTOs;
using TaskApp.Domain.Entities;
using TaskApp.Domain.Interfaces;

namespace TaskApp.Application.Services;

/// <summary>
/// Service layer that handles system logic for tasks
/// </summary>
public class TaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Get all tasks</summary>
    public async Task<IEnumerable<TaskDto>> GetAllAsync()
    {
        var tasks = await _repository.GetAllAsync();
        return tasks.Select(MapToDto);
    }

    /// <summary>Create a new task</summary>
    public async Task<TaskDto> CreateAsync(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Status = "todo"
        };
        var created = await _repository.CreateAsync(task);
        return MapToDto(created);
    }

    /// <summary>Complete a task - marks as done</summary>
    public async Task<TaskDto?> CompleteAsync(Guid id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null) return null;
        task.Status = "done";
        var updated = await _repository.UpdateAsync(task);
        return MapToDto(updated);
    }

    /// <summary>Update task status</summary>
    public async Task<TaskDto?> UpdateStatusAsync(Guid id, UpdateTaskStatusDto dto)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task == null) return null;
        task.Status = dto.Status;
        var updated = await _repository.UpdateAsync(task);
        return MapToDto(updated);
    }

    /// <summary>Soft delete a task</summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _repository.DeleteAsync(id);
    }

    /// <summary>Get task statistics</summary>
    public async Task<TaskStatsDto> GetStatsAsync()
    {
        var (completed, pending, deleted) = await _repository.GetStatsAsync();
        return new TaskStatsDto
        {
            Completed = completed,
            Pending = pending,
            Deleted = deleted
        };
    }

    /// <summary>Maps a TaskItem entity to TaskDto</summary>
    private static TaskDto MapToDto(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        IsDeleted = task.IsDeleted,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt
    };
}