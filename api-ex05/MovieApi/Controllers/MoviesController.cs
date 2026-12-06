using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/movies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(
        [FromQuery] string? genre,
        [FromQuery] int? year,
        [FromQuery] string? actor)
    {
        var movies = await serviceManager.MovieService.GetAllAsync(genre, year, actor);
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

        if (dto.GenreId is not null &&
            !await serviceManager.MovieService.GenreExistsAsync(dto.GenreId.Value))
            return BadRequest($"Genre with id {dto.GenreId} does not exist.");

        await serviceManager.MovieService.UpdateAsync(id, dto);
        return NoContent();
    }

    // POST: api/movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        if (dto.GenreId is not null &&
            !await serviceManager.MovieService.GenreExistsAsync(dto.GenreId.Value))
            return BadRequest($"Genre with id {dto.GenreId} does not exist.");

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