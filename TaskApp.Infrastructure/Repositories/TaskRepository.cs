using Microsoft.EntityFrameworkCore;
using TaskApp.Domain.Entities;
using TaskApp.Domain.Interfaces;
using TaskApp.Infrastructure.Persistence;

namespace TaskApp.Infrastructure.Repositories;

/// <summary>
/// Implementation of task repository using Entity Framework Core
/// </summary>
public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>Gets all non-deleted tasks</summary>
    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await _context.Tasks
            .Where(t => !t.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    /// <summary>Gets a task by id</summary>
    public async Task<TaskItem?> GetByIdAsync(Guid id)
    {
        return await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
    }

    /// <summary>Creates a new task</summary>
    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        task.Id = Guid.NewGuid();
        task.CreatedAt = DateTime.UtcNow;
        task.UpdatedAt = DateTime.UtcNow;
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    /// <summary>Updates an existing task</summary>
    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        task.UpdatedAt = DateTime.UtcNow;
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
        return task;
    }

    /// <summary>Soft deletes a task</summary>
    public async Task<bool> DeleteAsync(Guid id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return false;
        task.IsDeleted = true;
        task.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>Gets task statistics</summary>
    public async Task<(int completed, int pending, int deleted)> GetStatsAsync()
    {
        var completed = await _context.Tasks.CountAsync(t => t.Status == "done" && !t.IsDeleted);
        var pending = await _context.Tasks.CountAsync(t => t.Status != "done" && !t.IsDeleted);
        var deleted = await _context.Tasks.CountAsync(t => t.IsDeleted);
        return (completed, pending, deleted);
    }
}