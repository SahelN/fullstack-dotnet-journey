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
}
