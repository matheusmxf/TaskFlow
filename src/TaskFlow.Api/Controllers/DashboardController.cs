using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Services;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardController(TaskService taskService) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryResponse>> GetSummaryAsync(
        CancellationToken cancellationToken)
    {
        var response = await taskService.GetDashboardSummaryAsync(cancellationToken);

        return Ok(response);
    }
}