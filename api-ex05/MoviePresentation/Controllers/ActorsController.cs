using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Paging;

namespace MoviePresentation.Controllers;

[Route("api")]
[ApiController]
public class ActorsController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/actors
    [HttpGet("actors")]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
        [FromQuery] PagingParameters parameters)
    {
        var actors = await serviceManager.ActorService.GetAllAsync(parameters);
        return Ok(actors);
    }

    // GET: api/actors/{id}
    [HttpGet("actors/{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await serviceManager.ActorService.GetAsync(id);
        return actor is null ? NotFound() : Ok(actor);
    }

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
        var updated = await serviceManager.ActorService.UpdateAsync(id, dto);
        return updated ? NoContent() : NotFound();
    }

    // POST: api/movies/{movieId}/actors/{actorId}
    [HttpPost("movies/{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
    {
        if (!await serviceManager.MovieService.ExistsAsync(movieId))
            return NotFound($"Movie with id {movieId} does not exist.");

        if (!await serviceManager.ActorService.ExistsAsync(actorId))
            return NotFound($"Actor with id {actorId} does not exist.");

        if (await serviceManager.ActorService.IsInMovieAsync(movieId, actorId))
            return Problem(
                title: "Actor already in movie",
                detail: $"Actor {actorId} is already in movie {movieId}.",
                statusCode: StatusCodes.Status409Conflict);

        if (await serviceManager.ActorService.HasReachedActorLimitAsync(movieId))
            return Problem(
                title: "Actor limit reached",
                detail: $"Movie with id {movieId} is a documentary and can have at most 10 actors.",
                statusCode: StatusCodes.Status400BadRequest);

        await serviceManager.ActorService.AddToMovieAsync(movieId, actorId, string.Empty);
        return NoContent();
    }

    // POST: api/movies/{movieId}/actors
    [HttpPost("movies/{movieId}/actors")]
    public async Task<ActionResult<MovieActorDto>> AddActorToMovieWithRole(int movieId, MovieActorCreateDto dto)
    {
        var actorId = dto.ActorId!.Value;

        if (!await serviceManager.MovieService.ExistsAsync(movieId))
            return NotFound($"Movie with id {movieId} does not exist.");

        if (!await serviceManager.ActorService.ExistsAsync(actorId))
            return NotFound($"Actor with id {actorId} does not exist.");

        if (await serviceManager.ActorService.IsInMovieAsync(movieId, actorId))
            return Problem(
                title: "Actor already in movie",
                detail: $"Actor {actorId} is already in movie {movieId}.",
                statusCode: StatusCodes.Status409Conflict);

        if (await serviceManager.ActorService.HasReachedActorLimitAsync(movieId))
            return Problem(
                title: "Actor limit reached",
                detail: $"Movie with id {movieId} is a documentary and can have at most 10 actors.",
                statusCode: StatusCodes.Status400BadRequest);

        var result = await serviceManager.ActorService.AddToMovieAsync(movieId, actorId, dto.Role);
        return Created($"/api/movies/{movieId}/details", result);
    }
}