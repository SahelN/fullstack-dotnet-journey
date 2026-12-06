using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Entities;

namespace MovieData.Repositories;

public sealed class ReviewRepository(MovieContext context) : IReviewRepository
{
    public async Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId)
    {
        return await context.Reviews
            .Where(r => r.MovieId == movieId)
            .ToListAsync();
    }

    public async Task<Review?> GetAsync(int id)
    {
        return await context.Reviews
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public void Add(Review review) => context.Reviews.Add(review);

    public void Remove(Review review) => context.Reviews.Remove(review);
}
