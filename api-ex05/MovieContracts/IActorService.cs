using MovieCore.DTOs;

namespace MovieContracts;

public interface IActorService
{
    Task<IEnumerable<ActorDto>> GetAllAsync();
    Task<ActorDto?> GetAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<ActorDto> CreateAsync(ActorCreateDto dto);
    Task<bool> UpdateAsync(int id, ActorUpdateDto dto);
    Task<bool> IsInMovieAsync(int movieId, int actorId);
    Task<MovieActorDto> AddToMovieAsync(int movieId, int actorId, string role);
}