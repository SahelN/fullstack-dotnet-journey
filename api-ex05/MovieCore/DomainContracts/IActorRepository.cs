using MovieCore.Entities;

namespace MovieCore.DomainContracts;

public interface IActorRepository
{
    Task<IEnumerable<Actor>> GetAllAsync();
    Task<Actor?> GetAsync(int id);
    Task<bool> IsInMovieAsync(int movieId, int actorId);
    void Add(Actor actor);
    void AddToMovie(MovieActor movieActor);
}
