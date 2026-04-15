using Microsoft.AspNetCore.Mvc;

namespace IMDB_Project.Controllers;

[ApiController]
[Route("api/titles")]
public class TitlesController : ControllerBase
{
    private readonly ImdbService _svc;

    public TitlesController(ImdbService svc)
    {
        _svc = svc;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest("Query parameter 'q' is required.");
        var results = await _svc.SearchTitles(q);
        return Ok(results);
    }

    [HttpGet("{tconst}")]
    public async Task<IActionResult> GetDetails(string tconst)
    {
        var (details, cast) = await _svc.GetTitleDetails(tconst);
        if (details == null) return NotFound();
        return Ok(new { details, cast });
    }

    [HttpPost]
    public async Task<IActionResult> AddTitle([FromBody] AddTitleRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.PrimaryTitle))
            return BadRequest("PrimaryTitle is required.");
        var newTconst = await _svc.AddTitle(req);
        return Ok(new { tconst = newTconst });
    }

    [HttpPut("{tconst}")]
    public async Task<IActionResult> UpdateTitle(string tconst, [FromBody] UpdateTitleRequest req)
    {
        await _svc.UpdateTitle(tconst, req);
        return Ok();
    }

    [HttpDelete("{tconst}")]
    public async Task<IActionResult> DeleteTitle(string tconst)
    {
        await _svc.DeleteTitle(tconst);
        return Ok();
    }
}