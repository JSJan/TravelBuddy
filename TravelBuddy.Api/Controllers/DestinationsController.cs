using Microsoft.AspNetCore.Mvc;
using TravelBuddy.Api.Models;
using TravelBuddy.Api.Services;

namespace TravelBuddy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DestinationsController : ControllerBase
{
    private readonly DestinationService _service;

    public DestinationsController(DestinationService service) => _service = service;

    /// <summary>
    /// Get destinations with optional filters for region, category, and offbeat places.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Region? region = null,
        [FromQuery] string? category = null,
        [FromQuery] bool? offbeatOnly = null)
    {
        var results = await _service.GetAllAsync(region, category, offbeatOnly);
        return Ok(results);
    }

    /// <summary>
    /// Get full destination details including costs and travel options.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Get destinations recommended for a specific month (1-12).
    /// </summary>
    [HttpGet("by-month/{month:int}")]
    public async Task<IActionResult> GetByMonth(int month)
    {
        if (month < 1 || month > 12)
            return BadRequest("Month must be between 1 and 12.");

        var results = await _service.GetByMonthAsync(month);
        return Ok(results);
    }
}
