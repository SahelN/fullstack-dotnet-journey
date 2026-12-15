using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Paging;

namespace MoviePresentation.Controllers;

/// <summary>
/// Endpoints for actors and for adding actors to movies.
/// </summary>
[Route("api/v{version:apiVersion}")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class ActorsController(IServiceManager serviceManager) : ControllerBase
{
    /// <summary>
    /// Gets actors one page at a time.
    /// </summary>
    /// <param name="parameters">Page number and page size.</param>
    /// <returns>One page of actors with paging metadata.</returns>
    [HttpGet("actors")]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
        [FromQuery] PagingParameters parameters)
        => Ok(await serviceManager.ActorService.GetAllAsync(parameters));

    /// <summary>
    /// Gets a single actor by id.
    /// </summary>
    /// <remarks>Returns 404 Not Found if no actor has the given id.</remarks>
    /// <param name="id">The id of the actor.</param>
    /// <returns>The actor.</returns>
    [HttpGet("actors/{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
        => Ok(await serviceManager.ActorService.GetAsync(id));

    /// <summary>
    /// Creates a new actor.
    /// </summary>
    /// <remarks>The Location header points to the new actor.</remarks>
    /// <param name="dto">The actor to create.</param>
    /// <returns>The created actor.</returns>
    [HttpPost("actors")]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
    {
        var created = await serviceManager.ActorService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetActor), new { id = created.Id }, created);
    }

    /// <summary>
    /// Updates all fields of an actor.
    /// </summary>
    /// <remarks>Returns 404 Not Found if no actor has the given id.</remarks>
    /// <param name="id">The id of the actor to update.</param>
    /// <param name="dto">The new values for the actor.</param>
    [HttpPut("actors/{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto dto)
    {
        await serviceManager.ActorService.UpdateAsync(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Adds an existing actor to a movie, without a role.
    /// </summary>
    /// <remarks>
    /// Returns 404 Not Found if the movie or the actor does not exist,
    /// 409 Conflict if the actor is already in the movie,
    /// and 400 Bad Request if the movie is a documentary that already has 10 actors.
    /// </remarks>
    /// <param name="movieId">The id of the movie.</param>
    /// <param name="actorId">The id of the actor.</param>
    [HttpPost("movies/{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
    {
        await serviceManager.ActorService.AddToMovieAsync(movieId, actorId, string.Empty);
        return NoContent();
    }

    /// <summary>
    /// Adds an existing actor to a movie with a role.
    /// </summary>
    /// <remarks>
    /// Returns 404 Not Found if the movie or the actor does not exist,
    /// 409 Conflict if the actor is already in the movie,
    /// and 400 Bad Request if the movie is a documentary that already has 10 actors.
    /// </remarks>
    /// <param name="movieId">The id of the movie.</param>
    /// <param name="dto">The actor id and the role the actor plays.</param>
    /// <returns>The actor and role that were added.</returns>
    [HttpPost("movies/{movieId}/actors")]
    public async Task<ActionResult<MovieActorDto>> AddActorToMovieWithRole(int movieId, MovieActorCreateDto dto)
    {
        var result = await serviceManager.ActorService.AddToMovieAsync(movieId, dto.ActorId!.Value, dto.Role);  
        return Created($"/api/movies/{movieId}/details", result);
    }
}