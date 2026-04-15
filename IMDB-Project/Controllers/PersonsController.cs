using Microsoft.AspNetCore.Mvc;

namespace IMDB_Project.Controllers;

[ApiController]
[Route("api/persons")]
public class PersonsController : ControllerBase
{
    private readonly ImdbService _svc;

    public PersonsController(ImdbService svc)
    {
        _svc = svc;
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return BadRequest("Query parameter 'q' is required.");
        var results = await _svc.SearchPersons(q);
        return Ok(results);
    }

    [HttpGet("{nconst}")]
    public async Task<IActionResult> GetDetails(string nconst)
    {
        var results = await _svc.GetPersonDetails(nconst);
        if (results == null || results.Count == 0) return NotFound();
        return Ok(results);
    }

    [HttpPost]
    public async Task<IActionResult> AddPerson([FromBody] AddPersonRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.PrimaryName))
            return BadRequest("PrimaryName is required.");
        var newNconst = await _svc.AddPerson(req);
        return Ok(new { nconst = newNconst });
    }
}