using MovieCore.DTOs;
using MovieCore.Paging;

namespace MovieContracts;

public interface IMovieService
{
    Task<PagedResult<MovieDto>> GetAllAsync(MovieQueryParameters parameters);
    Task<MovieDto?> GetAsync(int id);
    Task<MovieDetailDto?> GetDetailsAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> GenreExistsAsync(int genreId);
    Task<bool> TitleExistsAsync(string title, int? excludeMovieId = null);
    Task<MovieDto> CreateAsync(MovieCreateDto dto);
    Task UpdateAsync(int id, MovieUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<MoviePatchDto?> GetForPatchAsync(int id);
    Task<bool> ExceedsDocumentaryBudgetAsync(int genreId, decimal? budget);
    Task PatchAsync(int id, MoviePatchDto dto);
}