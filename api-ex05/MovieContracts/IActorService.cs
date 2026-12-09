using MovieCore.DTOs;
using MovieCore.Paging;

namespace MovieContracts;

public interface IActorService
{
    Task<PagedResult<ActorDto>> GetAllAsync(PagingParameters parameters);
    Task<ActorDto> GetAsync(int id);
    Task<ActorDto> CreateAsync(ActorCreateDto dto);
    Task UpdateAsync(int id, ActorUpdateDto dto);
    Task<MovieActorDto> AddToMovieAsync(int movieId, int actorId, string role);
}