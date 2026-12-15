using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Paging;

namespace MoviePresentation.Controllers;

[Route("api/v{version:apiVersion}")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class ActorsController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/actors
    [HttpGet("actors")]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
        [FromQuery] PagingParameters parameters)
        => Ok(await serviceManager.ActorService.GetAllAsync(parameters));

    // GET: api/actors/{id}
    [HttpGet("actors/{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
        => Ok(await serviceManager.ActorService.GetAsync(id));

    // POST: api/actors
    [HttpPost("actors")]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
    {
        var created = await serviceManager.ActorService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetActor), new { id = created.Id }, created);
    }

    // PUT: api/actors/{id}
    [HttpPut("actors/{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto dto)
    {
        await serviceManager.ActorService.UpdateAsync(id, dto);
        return NoContent();
    }

    // POST: api/movies/{movieId}/actors/{actorId}
    [HttpPost("movies/{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
    {
        await serviceManager.ActorService.AddToMovieAsync(movieId, actorId, string.Empty);
        return NoContent();
    }

    // POST: api/movies/{movieId}/actors
    [HttpPost("movies/{movieId}/actors")]
    public async Task<ActionResult<MovieActorDto>> AddActorToMovieWithRole(int movieId, MovieActorCreateDto dto)
    {
        var result = await serviceManager.ActorService.AddToMovieAsync(movieId, dto.ActorId!.Value, dto.Role);  
        return Created($"/api/movies/{movieId}/details", result);
    }
}