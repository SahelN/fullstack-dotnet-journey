using Asp.Versioning;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Paging;

namespace MoviePresentation.Controllers;

/// <summary>
/// Endpoints for reading, creating, updating and deleting movies.
/// </summary>
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class MoviesController(IServiceManager serviceManager) : ControllerBase
{
    /// <summary>
    /// Gets all movies as a plain list (v1).
    /// </summary>
    /// <remarks>
    /// All filters are optional and can be combined. The movies are ordered by id.
    /// In v2 the same endpoint returns the movies one page at a time.
    /// </remarks>
    /// <param name="filter">Optional filters: genre name, release year and actor name.</param>
    /// <returns>A list of movies.</returns>
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMoviesV1(
        [FromQuery] MovieFilterParameters filter)
        => Ok(await serviceManager.MovieService.GetListAsync(filter));

    /// <summary>
    /// Gets movies one page at a time (v2).
    /// </summary>
    /// <remarks>
    /// All filters are optional and can be combined with paging. The movies are ordered by id.
    /// The response contains the movies in data and paging information in meta.
    /// </remarks>
    /// <param name="parameters">Optional filters plus page number and page size.</param>
    /// <returns>One page of movies with paging metadata.</returns>
    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMoviesV2(
        [FromQuery] MovieQueryParameters parameters)
        => Ok(await serviceManager.MovieService.GetAllAsync(parameters));

    /// <summary>
    /// Gets a single movie by id.
    /// </summary>
    /// <remarks>Returns 404 Not Found if no movie has the given id.</remarks>
    /// <param name="id">The id of the movie.</param>
    /// <returns>The movie.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
        => Ok(await serviceManager.MovieService.GetAsync(id));

    /// <summary>
    /// Gets a movie with its details, reviews and actors.
    /// </summary>
    /// <remarks>Returns 404 Not Found if no movie has the given id.</remarks>
    /// <param name="id">The id of the movie.</param>
    /// <returns>The movie with synopsis, language, budget, reviews and actors.</returns>
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        => Ok(await serviceManager.MovieService.GetDetailsAsync(id));

    /// <summary>
    /// Updates all fields of a movie.
    /// </summary>
    /// <remarks>
    /// The genre must exist (400 Bad Request) and the title must be unique (409 Conflict).
    /// Returns 404 Not Found if no movie has the given id.
    /// </remarks>
    /// <param name="id">The id of the movie to update.</param>
    /// <param name="dto">The new values for the movie.</param>
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        await serviceManager.MovieService.UpdateAsync(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Creates a new movie.
    /// </summary>
    /// <remarks>
    /// The genre must exist (400 Bad Request) and the title must be unique (409 Conflict).
    /// The Location header points to the new movie.
    /// </remarks>
    /// <param name="dto">The movie to create.</param>
    /// <returns>The created movie.</returns>
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var created = await serviceManager.MovieService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetMovie), new { id = created.Id }, created);
    }

    /// <summary>
    /// Deletes a movie.
    /// </summary>
    /// <remarks>Returns 404 Not Found if no movie has the given id.</remarks>
    /// <param name="id">The id of the movie to delete.</param>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        await serviceManager.MovieService.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// Updates selected fields of a movie with a JSON Patch document.
    /// </summary>
    /// <remarks>
    /// Can change both the movie (title, year, duration, genre) and its details (synopsis, language, budget).
    /// Example body: [ { "op": "replace", "path": "/title", "value": "New title" } ]
    ///
    /// The result is validated: the genre must exist, the title must be unique
    /// and a documentary can have a budget of at most 1 000 000.
    /// Returns 404 Not Found if no movie has the given id.
    /// </remarks>
    /// <param name="id">The id of the movie to patch.</param>
    /// <param name="patchDocument">The JSON Patch operations to apply.</param>
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchMovie(int id, JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        var dto = await serviceManager.MovieService.GetForPatchAsync(id);

        patchDocument.ApplyTo(dto, error =>
            ModelState.AddModelError(error.AffectedObject?.GetType().Name ?? "Patch", error.ErrorMessage));

        if (!ModelState.IsValid || !TryValidateModel(dto))
            return ValidationProblem(ModelState);

        await serviceManager.MovieService.PatchAsync(id, dto);
        return NoContent();
    }
}