using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Entities;
using MovieCore.Paging;

namespace MovieData.Repositories;

public sealed class ReviewRepository(MovieContext context) : IReviewRepository
{
    public async Task<PagedResult<Review>> GetByMovieIdAsync(int movieId, PagingParameters parameters)
    {
        var query = context.Reviews.Where(r => r.MovieId == movieId);

        var totalItems = await query.CountAsync();

        var items = await query
            .OrderBy(r => r.Id)
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        return new PagedResult<Review>(items,
            new PaginationMetadata(totalItems, parameters.Page, parameters.PageSize));
    }

    public async Task<Review?> GetAsync(int id)
    {
        return await context.Reviews
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<int> CountByMovieIdAsync(int movieId)
    {
        return await context.Reviews.CountAsync(r => r.MovieId == movieId);
    }

    public void Add(Review review) => context.Reviews.Add(review);

    public void Remove(Review review) => context.Reviews.Remove(review);
}
