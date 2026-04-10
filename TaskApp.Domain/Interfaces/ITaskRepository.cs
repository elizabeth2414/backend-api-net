using TaskApp.Domain.Entities;

namespace TaskApp.Domain.Interfaces;

/// <summary>
/// Abstract contract for task repository operations
/// </summary>
public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(Guid id);
    Task<TaskItem> CreateAsync(TaskItem task);
    Task<TaskItem> UpdateAsync(TaskItem task);
    Task<bool> DeleteAsync(Guid id);
    Task<(int completed, int pending, int deleted)> GetStatsAsync();
}