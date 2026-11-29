using Microsoft.AspNetCore.Mvc;
using Persistence.DTOs.Tmdb.Search;
using Persistence.Services;

namespace movie_tracker.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TmdbSearchController : ControllerBase
{
    private readonly TmdbService _tmdbService;

    public TmdbSearchController(TmdbService tmdbService)
    {
        _tmdbService = tmdbService;
    }

    [HttpGet("multi")]
    public async Task<IActionResult> Search(
        [FromQuery] TmdbSearchRequestDto filters)
    {
        var result = await _tmdbService.SearchAsync(filters);

        return Ok(result);
    }
}