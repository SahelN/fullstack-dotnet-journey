using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Paging;

namespace MovieApi.Controllers;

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
}