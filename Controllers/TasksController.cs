using Microsoft.AspNetCore.Mvc;
using TaskAPI.DTOs;
using TaskAPI.Models;
using TaskAPI.Repositories;

namespace TaskAPI.Controllers;

[ApiController]
[Route("tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repository;

    public TasksController(ITaskRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10, [FromQuery] int? userId = null, [FromQuery] int? categoryId = null)
    {
        var tasks = await _repository.GetAllAsync(page, pageSize, userId, categoryId);
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromQuery] int id)
    {
        var task = await _repository.GetByIdAsync(id);
        if (task is null) return NotFound(new { message = "Task not found" });
        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            UserId = request.UserId,
            CategoryId = request.CategoryId
        };

        task.Id = await _repository.CreateAsync(task);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest request)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return NotFound(new { message = "Task not found" });

        existing.Title = request.Title;
        existing.Description = request.Description;
        existing.UserId = request.UserId;
        existing.CategoryId = request.CategoryId;

        await _repository.UpdateAsync(id, existing);
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted) return NotFound(new { message = "Task not found" });
        return NoContent();
    }
}
