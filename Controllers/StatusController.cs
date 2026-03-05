using APITest.Dtos;
using APITest.Services;
using Microsoft.AspNetCore.Mvc;

namespace APITest.Controllers;

/// <summary>
/// Controller responsible for status change evaluation.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class StatusController(IStatusEvaluationService statusEvaluationService) : ControllerBase
{
    /// <summary>
    /// Evaluates incoming status and returns resulting statuses.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<StatusResultDto>> Post([FromBody] StatusDto request, CancellationToken cancellationToken)
    {
        var response = await statusEvaluationService.EvaluateAsync(request, cancellationToken);
        return Ok(response);
    }
}
