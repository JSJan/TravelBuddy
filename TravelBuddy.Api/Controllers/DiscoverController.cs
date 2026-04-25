using Microsoft.AspNetCore.Mvc;
using TravelBuddy.Api.Models.Dto;
using TravelBuddy.Api.Services;

namespace TravelBuddy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiscoverController : ControllerBase
{
    private readonly AiDiscoveryService _service;

    public DiscoverController(AiDiscoveryService service) => _service = service;

    /// <summary>
    /// AI-powered destination discovery. Works with or without an OpenAI key.
    /// Without key: returns curated fallback suggestions with social links.
    /// With key: returns AI-generated suggestions tailored to the query.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Discover([FromBody] AiDiscoverRequest request)
    {
        var result = await _service.DiscoverAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// Quick discover with just a text query.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> DiscoverGet([FromQuery] string? q, [FromQuery] string? region, [FromQuery] string? style, [FromQuery] int? budget, [FromQuery] int? month)
    {
        var request = new AiDiscoverRequest(q, region, style, budget, month);
        var result = await _service.DiscoverAsync(request);
        return Ok(result);
    }
}
