using MovieCore.DTOs;
using MovieCore.Paging;

namespace MovieContracts;

public interface IActorService
{
    Task<PagedResult<ActorDto>> GetAllAsync(PagingParameters parameters);
    Task<ActorDto?> GetAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<ActorDto> CreateAsync(ActorCreateDto dto);
    Task<bool> UpdateAsync(int id, ActorUpdateDto dto);
    Task<bool> IsInMovieAsync(int movieId, int actorId);
    Task<bool> HasReachedActorLimitAsync(int movieId);
    Task<MovieActorDto> AddToMovieAsync(int movieId, int actorId, string role);
}