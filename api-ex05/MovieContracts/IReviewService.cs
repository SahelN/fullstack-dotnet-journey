using MovieCore.DTOs;
using MovieCore.Paging;

namespace MovieContracts;

public interface IReviewService
{
    Task<PagedResult<ReviewDto>?> GetByMovieIdAsync(int movieId, PagingParameters parameters);
    Task<bool> HasReachedReviewLimitAsync(int movieId);
    Task<ReviewDto?> CreateAsync(int movieId, ReviewCreateDto dto);
    Task<bool> DeleteAsync(int id);
}