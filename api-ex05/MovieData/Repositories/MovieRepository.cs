using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Entities;

namespace MovieData.Repositories;

public sealed class MovieRepository(MovieContext context) : IMovieRepository
{
    public async Task<IEnumerable<Movie>> GetAllAsync(string? genre, int? year, string? actor)
    {
        IQueryable<Movie> query = context.Movies
            .Include(m => m.Genre);

        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(m => m.Genre != null && m.Genre.Name == genre);

        if (year is not null)
            query = query.Where(m => m.Year == year);

        if (!string.IsNullOrWhiteSpace(actor))
            query = query.Where(m => m.MovieActors.Any(ma => ma.Actor.Name == actor));

        return await query.ToListAsync();
    }

    public async Task<Movie?> GetAsync(int id)
    {
        return await context.Movies
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Movie?> GetWithDetailsAsync(int id)
    {
        return await context.Movies
            .Include(m => m.Genre)
            .Include(m => m.MovieDetails)
            .Include(m => m.Reviews)
            .Include(m => m.MovieActors)
                .ThenInclude(ma => ma.Actor)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<bool> AnyAsync(int id)
    {
        return await context.Movies.AnyAsync(m => m.Id == id);
    }

    public void Add(Movie movie) => context.Movies.Add(movie);

    public void Update(Movie movie) => context.Movies.Update(movie);

    public void Remove(Movie movie) => context.Movies.Remove(movie);
}