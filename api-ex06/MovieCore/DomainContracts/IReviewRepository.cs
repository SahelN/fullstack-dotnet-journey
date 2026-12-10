using MovieCore.Entities;
using MovieCore.Paging;

namespace MovieCore.DomainContracts;

public interface IReviewRepository
{
    Task<PagedResult<Review>> GetByMovieIdAsync(int movieId, PagingParameters parameters);
    Task<Review?> GetAsync(int id);
    Task<int> CountByMovieIdAsync(int movieId);
    void Add(Review review);
    void Remove(Review review);
}
