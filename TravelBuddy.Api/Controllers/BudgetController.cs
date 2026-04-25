using Microsoft.AspNetCore.Mvc;
using TravelBuddy.Api.Models.Dto;
using TravelBuddy.Api.Services;

namespace TravelBuddy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BudgetController : ControllerBase
{
    private readonly BudgetService _service;

    public BudgetController(BudgetService service) => _service = service;

    /// <summary>
    /// Calculate total trip budget for a destination, number of days, people, and budget level.
    /// </summary>
    [HttpPost("calculate")]
    public async Task<IActionResult> Calculate([FromBody] TripBudgetRequest request)
    {
        var result = await _service.CalculateAsync(request);
        return result is null
            ? NotFound("Destination or budget level not found.")
            : Ok(result);
    }
}
