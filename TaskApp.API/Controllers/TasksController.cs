using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TaskApp.API.Hubs;
using TaskApp.Application.DTOs;
using TaskApp.Application.Services;

namespace TaskApp.API.Controllers;

/// <summary>
/// REST API controller for task management
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TaskService _taskService;
    private readonly IHubContext<TaskHub> _hubContext;

    public TasksController(TaskService taskService, IHubContext<TaskHub> hubContext)
    {
        _taskService = taskService;
        _hubContext = hubContext;
    }

    /// <summary>GET api/tasks - List all tasks</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tasks = await _taskService.GetAllAsync();
        return Ok(tasks);
    }

    /// <summary>POST api/tasks - Create a new task</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Title is required");

        var task = await _taskService.CreateAsync(dto);
        await NotifyStatsUpdate();
        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    /// <summary>PATCH api/tasks/{id}/complete - Mark task as completed</summary>
    [HttpPatch("{id}/complete")]
    public async Task<IActionResult> Complete(Guid id)
    {
        var task = await _taskService.CompleteAsync(id);
        if (task == null) return NotFound("Task not found");
        await NotifyStatsUpdate();
        return Ok(task);
    }

    /// <summary>PATCH api/tasks/{id}/status - Update task status</summary>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTaskStatusDto dto)
    {
        var validStatuses = new[] { "todo", "in_progress", "done" };
        if (!validStatuses.Contains(dto.Status))
            return BadRequest("Invalid status. Use: todo, in_progress, done");

        var task = await _taskService.UpdateStatusAsync(id, dto);
        if (task == null) return NotFound("Task not found");
        await NotifyStatsUpdate();
        return Ok(task);
    }

    /// <summary>DELETE api/tasks/{id} - Soft delete a task</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _taskService.DeleteAsync(id);
        if (!result) return NotFound("Task not found");
        await NotifyStatsUpdate();
        return Ok(new { message = "Task deleted successfully" });
    }

    /// <summary>GET api/tasks/stats - Get task statistics</summary>
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _taskService.GetStatsAsync();
        return Ok(stats);
    }

    /// <summary>Notifies all WebSocket clients with updated stats</summary>
    private async Task NotifyStatsUpdate()
    {
        var stats = await _taskService.GetStatsAsync();
        await _hubContext.Clients.All.SendAsync("ReceiveStatsUpdate", 
            stats.Completed, stats.Pending, stats.Deleted);
    }
}