using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.DTOs;

namespace MovieData.Repositories;

public sealed class ReportRepository(MovieContext context) : IReportRepository
{
    public async Task<IEnumerable<GenreMoviesDto>> GetTop5MoviesPerGenreAsync()
    {
        return await context.Genres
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
    }

    public async Task<IEnumerable<GenreAverageRatingDto>> GetAverageRatingPerGenreAsync()
    {
        return await context.Genres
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
    }

    public async Task<IEnumerable<ActorMovieCountDto>> GetMostActiveActorsAsync()
    {
        if (!await context.Actors.AnyAsync())
        {
            return new List<ActorMovieCountDto>();
        }

        var maxCount = await context.Actors.MaxAsync(a => a.MovieActors.Count);

        return await context.Actors
            .Where(a => a.MovieActors.Count == maxCount)
            .Select(a => new ActorMovieCountDto
            {
                Id = a.Id,
                Name = a.Name,
                MovieCount = a.MovieActors.Count
            })
            .OrderBy(a => a.Name)
            .ToListAsync();
    }

    public async Task<MovieRatingDto?> GetMovieWithMostReviewsAsync()
    {
        return await context.Movies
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
    }

    public async Task<IEnumerable<GenreMovieCountDto>> GetPopularGenresAsync()
    {
        return await context.Genres
            .Select(g => new GenreMovieCountDto
            {
                Genre = g.Name,
                MovieCount = g.Movies.Count
            })
            .OrderByDescending(g => g.MovieCount)
            .ThenBy(g => g.Genre)
            .ToListAsync();
    }
}