using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Entities;

namespace MovieData.Repositories;

public sealed class ActorRepository(MovieContext context) : IActorRepository
{
    public async Task<IEnumerable<Actor>> GetAllAsync()
    {
        return await context.Actors.ToListAsync();
    }

    public async Task<Actor?> GetAsync(int id)
    {
        return await context.Actors.FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<bool> IsInMovieAsync(int movieId, int actorId)
    {
        return await context.MovieActors.AnyAsync(m => m.MovieId == movieId && m.ActorId == actorId);
    }

    public void Add(Actor actor) => context.Actors.Add(actor);

    public void AddToMovie(MovieActor movieActor) => context.MovieActors.Add(movieActor);
}
