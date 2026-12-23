using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Services;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public sealed class TasksController(TaskService taskService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<TaskResponse>>> GetAllAsync(
    [FromQuery] TaskQueryRequest query,
    CancellationToken cancellationToken)
    {
        var response = await taskService.QueryAsync(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var task = await taskService.GetByIdAsync(id, cancellationToken);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        CreateTaskRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var task = await taskService.CreateAsync(request, cancellationToken);

            return CreatedAtAction("GetById", new { id = task.Id }, task);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(
        int id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var task = await taskService.UpdateAsync(id, request, cancellationToken);

            if (task is null)
            {
                return NotFound();
            }

            return Ok(task);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var deleted = await taskService.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPatch("{id:int}/complete")]
    public async Task<IActionResult> CompleteAsync(int id, CancellationToken cancellationToken)
    {
        var task = await taskService.CompleteAsync(id, cancellationToken);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpPatch("{id:int}/reopen")]
    public async Task<IActionResult> ReopenAsync(int id, CancellationToken cancellationToken)
    {
        var task = await taskService.ReopenAsync(id, cancellationToken);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }
}