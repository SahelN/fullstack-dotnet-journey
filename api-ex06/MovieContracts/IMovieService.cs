using MovieCore.DTOs;
using MovieCore.Paging;

namespace MovieContracts;

public interface IMovieService
{
    Task<PagedResult<MovieDto>> GetAllAsync(MovieQueryParameters parameters);
    Task<IEnumerable<MovieDto>> GetListAsync(MovieFilterParameters filter);
    Task<MovieDto> GetAsync(int id);
    Task<MovieDetailDto> GetDetailsAsync(int id);
    Task<MovieDto> CreateAsync(MovieCreateDto dto);
    Task UpdateAsync(int id, MovieUpdateDto dto);
    Task DeleteAsync(int id);
    Task<MoviePatchDto> GetForPatchAsync(int id);
    Task PatchAsync(int id, MoviePatchDto dto);
}