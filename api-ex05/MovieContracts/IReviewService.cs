using MovieCore.DTOs;

namespace MovieContracts;

public interface IReviewService
{
    Task<IEnumerable<ReviewDto>?> GetByMovieIdAsync(int movieId);
    Task<ReviewDto?> CreateAsync(int movieId, ReviewCreateDto dto);
    Task<bool> DeleteAsync(int id);
}