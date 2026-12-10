using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Entities;
using MovieCore.Paging;

namespace MovieData.Repositories;

public sealed class MovieRepository(MovieContext context) : IMovieRepository
{
    public async Task<PagedResult<Movie>> GetAllAsync(MovieQueryParameters parameters)
    {
        IQueryable<Movie> query = context.Movies
            .Include(m => m.Genre);

        if (!string.IsNullOrWhiteSpace(parameters.Genre))
            query = query.Where(m => m.Genre != null && m.Genre.Name == parameters.Genre);

        if (parameters.Year is not null)
            query = query.Where(m => m.Year == parameters.Year);

        if (!string.IsNullOrWhiteSpace(parameters.Actor))
            query = query.Where(m => m.MovieActors.Any(ma => ma.Actor.Name == parameters.Actor));

        var totalItems = await query.CountAsync();

        var items = await query
            .OrderBy(m => m.Id)
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        return new PagedResult<Movie>(items,
            new PaginationMetadata(totalItems, parameters.Page, parameters.PageSize));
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

    public async Task<bool> TitleExistsAsync(string title, int? excludeMovieId = null)
    {
        return await context.Movies.AnyAsync(m =>
            m.Title == title &&
            (excludeMovieId == null || m.Id != excludeMovieId));
    }
    public void Add(Movie movie) => context.Movies.Add(movie);

    public void Update(Movie movie) => context.Movies.Update(movie);

    public void Remove(Movie movie) => context.Movies.Remove(movie);
}