using Microsoft.AspNetCore.Mvc;
using TravelBuddy.Api.Services;

namespace TravelBuddy.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisaController : ControllerBase
{
    private readonly VisaService _service;

    public VisaController(VisaService service) => _service = service;

    /// <summary>
    /// Get visa information for all supported countries.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var results = await _service.GetAllAsync();
        return Ok(results);
    }

    /// <summary>
    /// Get visa information for a specific country.
    /// </summary>
    [HttpGet("{country}")]
    public async Task<IActionResult> GetByCountry(string country)
    {
        var result = await _service.GetByCountryAsync(country);
        return result is null ? NotFound() : Ok(result);
    }
}
