using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Entities;
using MovieCore.Paging;

namespace MovieData.Repositories;

public sealed class ActorRepository(MovieContext context) : IActorRepository
{
    public async Task<PagedResult<Actor>> GetAllAsync(PagingParameters parameters)
    {
        var totalItems = await context.Actors.CountAsync();

        var items = await context.Actors
            .OrderBy(a => a.Id)
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        return new PagedResult<Actor>(items,
            new PaginationMetadata(totalItems, parameters.Page, parameters.PageSize));
    }

    public async Task<Actor?> GetAsync(int id)
    {
        return await context.Actors.FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<bool> IsInMovieAsync(int movieId, int actorId)
    {
        return await context.MovieActors.AnyAsync(m => m.MovieId == movieId && m.ActorId == actorId);
    }

    public async Task<int> CountByMovieIdAsync(int movieId)
    {
        return await context.MovieActors.CountAsync(ma => ma.MovieId == movieId);
    }

    public void Add(Actor actor) => context.Actors.Add(actor);

    public void AddToMovie(MovieActor movieActor) => context.MovieActors.Add(movieActor);
}
