using Asp.Versioning;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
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
public class MoviesController(IServiceManager serviceManager, ILogger<MoviesController> logger) : ControllerBase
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
    {
        logger.LogDebug("Getting movies (v1) with filter Genre={Genre}, Year={Year}, Actor={Actor}",
            filter.Genre, filter.Year, filter.Actor);

        var movies = await serviceManager.MovieService.GetListAsync(filter);

        logger.LogDebug("Found {MovieCount} movies (v1)", movies.Count());
        return Ok(movies);
    }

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
    {
        logger.LogDebug("Getting movies (v2) page {Page} with page size {PageSize}, filter Genre={Genre}, Year={Year}, Actor={Actor}",
            parameters.Page, parameters.PageSize, parameters.Genre, parameters.Year, parameters.Actor);

        var movies = await serviceManager.MovieService.GetAllAsync(parameters);

        logger.LogDebug("Returning page {CurrentPage} of {TotalPages} ({TotalItems} movies in total)",
            movies.Meta.CurrentPage, movies.Meta.TotalPages, movies.Meta.TotalItems);
        return Ok(movies);
    }

    /// <summary>
    /// Gets a single movie by id.
    /// </summary>
    /// <remarks>Returns 404 Not Found if no movie has the given id.</remarks>
    /// <param name="id">The id of the movie.</param>
    /// <returns>The movie.</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        logger.LogDebug("Getting movie with id {MovieId}", id);

        var movie = await serviceManager.MovieService.GetAsync(id);
        return Ok(movie);
    }

    /// <summary>
    /// Gets a movie with its details, reviews and actors.
    /// </summary>
    /// <remarks>Returns 404 Not Found if no movie has the given id.</remarks>
    /// <param name="id">The id of the movie.</param>
    /// <returns>The movie with synopsis, language, budget, reviews and actors.</returns>
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        logger.LogDebug("Getting details for movie with id {MovieId}", id);

        var movie = await serviceManager.MovieService.GetDetailsAsync(id);
        return Ok(movie);
    }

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
        logger.LogDebug("Updating movie with id {MovieId}", id);

        await serviceManager.MovieService.UpdateAsync(id, dto);

        logger.LogInformation("Movie {MovieId} updated", id);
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
        logger.LogDebug("Creating movie with title {Title}", dto.Title);

        var created = await serviceManager.MovieService.CreateAsync(dto);

        logger.LogInformation("Movie {MovieId} created with title {Title}", created.Id, created.Title);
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
        logger.LogDebug("Deleting movie with id {MovieId}", id);

        await serviceManager.MovieService.DeleteAsync(id);

        logger.LogInformation("Movie {MovieId} deleted", id);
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
        logger.LogDebug("Patching movie with id {MovieId} with {OperationCount} operations",
            id, patchDocument.Operations.Count);

        var dto = await serviceManager.MovieService.GetForPatchAsync(id);

        patchDocument.ApplyTo(dto, error =>
            ModelState.AddModelError(error.AffectedObject?.GetType().Name ?? "Patch", error.ErrorMessage));

        if (!ModelState.IsValid || !TryValidateModel(dto))
        {
            logger.LogWarning("Patch for movie {MovieId} was rejected because the result is not valid", id);
            return ValidationProblem(ModelState);
        }

        await serviceManager.MovieService.PatchAsync(id, dto);

        logger.LogInformation("Movie {MovieId} patched", id);
        return NoContent();
    }
}