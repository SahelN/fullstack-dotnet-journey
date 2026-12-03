using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.DTOs;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly MovieContext _context;
    public ReportsController(MovieContext context)
    {
        _context = context;
    }

    //GET api/reports/movies/top5pergenre
    [HttpGet("movies/top5pergenre")]
    public async Task<ActionResult<IEnumerable<GenreMoviesDto>>> GetMovieTop5PerGenre()
    {
        var result = await _context.Genres
            .Where(g => g.Movies.Any(m => m.Reviews.Any()))
            .Select(g => new GenreMoviesDto
            {
                Genre = g.Name,
                Movies = g.Movies
                    .Where(m => m.Reviews.Any())
                    .OrderByDescending(m => m.Reviews.Average(r => (double)r.Rating))
                    .Take(5)
                    .Select(m => new MovieRatingDto
                    {
                        Id = m.Id,
                        Title = m.Title,
                        AverageRating = Math.Round(m.Reviews.Average(r => (double)r.Rating), 2),
                        ReviewCount = m.Reviews.Count
                    })
                    .ToList()
            })
            .OrderBy(g => g.Genre)
            .ToListAsync();

        return Ok(result);
    }

    // GET /api/reports/movies/average-ratings
    [HttpGet("movies/average-ratings")]
    public async Task<ActionResult<IEnumerable<GenreAverageRatingDto>>> GetAverageRatingPerGenre()
    {
        var result = await _context.Genres
            .Where(g => g.Movies.Any(m => m.Reviews.Any()))
            .Select(g => new GenreAverageRatingDto
            {
                Genre = g.Name,
                AverageRating = Math.Round(
                g.Movies
                    .SelectMany(m => m.Reviews)
                    .Average(r => (double)r.Rating), 2)
            })
            .OrderByDescending(g => g.AverageRating)
            .ToListAsync();

        return Ok(result);
    }


    // GET: api/reports/actors/most-active
    [HttpGet("actors/most-active")]
    public async Task<ActionResult<IEnumerable<ActorMovieCountDto>>> GetMostActiveActors()
    {
        if (!await _context.Actors.AnyAsync())
        {
            return Ok(new List<ActorMovieCountDto>());
        }

        var maxCount = await _context.Actors.MaxAsync(a => a.MovieActors.Count);

        var result = await _context.Actors
            .Where(a => a.MovieActors.Count == maxCount)
            .Select(a => new ActorMovieCountDto
            {
                Id = a.Id,
                Name = a.Name,
                MovieCount = a.MovieActors.Count
            })
            .OrderBy(a => a.Name)
            .ToListAsync();

        return Ok(result);
    }

    // GET: api/reports/movies/with-most-reviews
    [HttpGet("movies/with-most-reviews")]
    public async Task<ActionResult<MovieRatingDto>> GetMovieWithMostReviews()
    {
        var result = await _context.Movies
            .Where(m => m.Reviews.Any())
            .OrderByDescending(m => m.Reviews.Count)
            .Select(m => new MovieRatingDto
            {
                Id = m.Id,
                Title = m.Title,
                AverageRating = Math.Round(m.Reviews.Average(r => (double)r.Rating), 2),
                ReviewCount = m.Reviews.Count
            })
            .FirstOrDefaultAsync();

        if (result is null)
        {
            return NotFound("No movies with reviews found.");
        }

        return Ok(result);
    }

    // GET: api/reports/genres/popular
    [HttpGet("genres/popular")]
    public async Task<ActionResult<IEnumerable<GenreMovieCountDto>>> GetPopularGenres()
    {
        var result = await _context.Genres
            .Select(g => new GenreMovieCountDto
            {
                Genre = g.Name,
                MovieCount = g.Movies.Count
            })
            .OrderByDescending(g => g.MovieCount)
            .ToListAsync();

        return Ok(result);
    }
}
