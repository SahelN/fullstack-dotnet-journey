using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Paging;

namespace MoviePresentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/movies
    [HttpGet]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
        [FromQuery] MovieQueryParameters parameters)
    {
        var movies = await serviceManager.MovieService.GetAllAsync(parameters);
        return Ok(movies);
    }

    // GET: api/movies/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movie = await serviceManager.MovieService.GetAsync(id);
        return movie is null ? NotFound() : Ok(movie);
    }

    // GET: api/movies/{id}/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        var movie = await serviceManager.MovieService.GetDetailsAsync(id);
        return movie is null ? NotFound() : Ok(movie);
    }

    // PUT: api/movies/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        if (!await serviceManager.MovieService.ExistsAsync(id))
            return NotFound();

        if (!await serviceManager.MovieService.GenreExistsAsync(dto.GenreId!.Value))
            return Problem(
                title: "Genre not found",
                detail: $"Genre with id {dto.GenreId} does not exist. A movie must belong to an existing genre.",
                statusCode: StatusCodes.Status400BadRequest);

        if (await serviceManager.MovieService.TitleExistsAsync(dto.Title, id))
            return Problem(
                title: "Title already exists",
                detail: $"A movie with the title '{dto.Title}' already exists.",
                statusCode: StatusCodes.Status409Conflict);

        await serviceManager.MovieService.UpdateAsync(id, dto);
        return NoContent();
    }

    // POST: api/movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        if (!await serviceManager.MovieService.GenreExistsAsync(dto.GenreId!.Value))
            return Problem(
                title: "Genre not found",
                detail: $"Genre with id {dto.GenreId} does not exist. A movie must belong to an existing genre.",
                statusCode: StatusCodes.Status400BadRequest);

        if (await serviceManager.MovieService.TitleExistsAsync(dto.Title))
            return Problem(
                title: "Title already exists",
                detail: $"A movie with the title '{dto.Title}' already exists.",
                statusCode: StatusCodes.Status409Conflict);

        var created = await serviceManager.MovieService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetMovie), new { id = created.Id }, created);
    }

    // DELETE: api/movies/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var deleted = await serviceManager.MovieService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    // PATCH: api/movies/{id}
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchMovie(int id, JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        var dto = await serviceManager.MovieService.GetForPatchAsync(id);
        if (dto is null)
            return NotFound();

        patchDocument.ApplyTo(dto, error =>
            ModelState.AddModelError(error.AffectedObject?.GetType().Name ?? "Patch", error.ErrorMessage));

        if (!ModelState.IsValid || !TryValidateModel(dto))
            return ValidationProblem(ModelState);

        if (!await serviceManager.MovieService.GenreExistsAsync(dto.GenreId!.Value))
            return Problem(
                title: "Genre not found",
                detail: $"Genre with id {dto.GenreId} does not exist. A movie must belong to an existing genre.",
                statusCode: StatusCodes.Status400BadRequest);

        if (await serviceManager.MovieService.TitleExistsAsync(dto.Title, id))
            return Problem(
                title: "Title already exists",
                detail: $"A movie with the title '{dto.Title}' already exists.",
                statusCode: StatusCodes.Status409Conflict);

        if (await serviceManager.MovieService.ExceedsDocumentaryBudgetAsync(dto.GenreId!.Value, dto.Budget))
            return Problem(
                title: "Documentary budget too high",
                detail: "A documentary can have a budget of at most 1 000 000.",
                statusCode: StatusCodes.Status400BadRequest);

        await serviceManager.MovieService.PatchAsync(id, dto);
        return NoContent();
    }
}