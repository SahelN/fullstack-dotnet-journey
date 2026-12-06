using Microsoft.AspNetCore.Mvc;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MoviesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    public MoviesController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/movies
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(
        [FromQuery] string? genre,
        [FromQuery] int? year,
        [FromQuery] string? actor)
    {
        var movies = await _unitOfWork.Movies.GetAllAsync(genre, year, actor);

        var dtos = movies.Select(m => new MovieDto
        {
            Id = m.Id,
            Title = m.Title,
            Year = m.Year,
            Duration = m.Duration,
            Genre = m.Genre?.Name
        });

        return Ok(dtos);
    }

    // GET: api/movies/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movie = await _unitOfWork.Movies.GetAsync(id);

        if (movie is null)
            return NotFound();

        var dto = new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genre = movie.Genre?.Name
        };

        return Ok(dto);
    }

    // GET: api/movies/{id}/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
    {
        var movie = await _unitOfWork.Movies.GetWithDetailsAsync(id);

        if (movie is null)
        {
            return NotFound();
        }

        var dto = new MovieDetailDto
        {
            // Movie data
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genre = movie.Genre?.Name,

            // MovieDetails (flattened)
            Synopsis = movie.MovieDetails?.Synopsis,
            Language = movie.MovieDetails?.Language,
            Budget = movie.MovieDetails?.Budget,

            // Related lists
            Reviews = movie.Reviews
                    .Select(r => new ReviewDto
                    {
                        Id = r.Id,
                        ReviewerName = r.ReviewerName,
                        Comment = r.Comment,
                        Rating = r.Rating
                    })
                    .ToList(),

            Actors = movie.MovieActors
                    .Select(ma => new MovieActorDto
                    {
                        ActorId = ma.Actor.Id,
                        Name = ma.Actor.Name,
                        Role = ma.Role
                    })
                    .ToList()
        };

        return Ok(dto);
    }

    // PUT: api/movies/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        var movie = await _unitOfWork.Movies.GetAsync(id);

        if (movie is null)
        {
            return NotFound();
        }

        if (dto.GenreId is not null &&
            !await _unitOfWork.Genres.AnyAsync(dto.GenreId.Value))
            return BadRequest($"Genre with id {dto.GenreId} does not exist.");

        movie.Title = dto.Title;
        movie.Year = dto.Year;
        movie.Duration = dto.Duration;
        movie.GenreId = dto.GenreId;

        await _unitOfWork.CompleteAsync();
        return NoContent();
    }

    // POST: api/movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        if (dto.GenreId is not null &&
            !await _unitOfWork.Genres.AnyAsync(dto.GenreId.Value))
            return BadRequest($"Genre with id {dto.GenreId} does not exist.");

        var movie = new Movie
        {
            Title = dto.Title,
            Year = dto.Year,
            Duration = dto.Duration,
            GenreId = dto.GenreId
        };

        _unitOfWork.Movies.Add(movie);
        await _unitOfWork.CompleteAsync();

        var created = await _unitOfWork.Movies.GetAsync(movie.Id);

        var result = new MovieDto
        {
            Id = created!.Id,
            Title = created.Title,
            Year = created.Year,
            Duration = created.Duration,
            Genre = created.Genre?.Name
        };

        return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, result);
    }

    // DELETE: api/movies/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _unitOfWork.Movies.GetAsync(id);
        if (movie is null)
        {
            return NotFound();
        }

        _unitOfWork.Movies.Remove(movie);
        await _unitOfWork.CompleteAsync();

        return NoContent();
    }
}
