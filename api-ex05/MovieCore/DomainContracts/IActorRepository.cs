using MovieCore.Entities;
using MovieCore.Paging;

namespace MovieCore.DomainContracts;

public interface IActorRepository
{
    Task<PagedResult<Actor>> GetAllAsync(PagingParameters parameters);
    Task<Actor?> GetAsync(int id);
    Task<bool> IsInMovieAsync(int movieId, int actorId);
    void Add(Actor actor);
    void AddToMovie(MovieActor movieActor);
}
