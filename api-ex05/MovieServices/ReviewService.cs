using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;

namespace MovieServices;

public sealed class ReviewService(IUnitOfWork unitOfWork) : IReviewService
{
    public async Task<IEnumerable<ReviewDto>?> GetByMovieIdAsync(int movieId)
    {
        if (!await unitOfWork.Movies.AnyAsync(movieId)) return null;

        var reviews = await unitOfWork.Reviews.GetByMovieIdAsync(movieId);
        return reviews.Select(ToDto);
    }

    public async Task<ReviewDto?> CreateAsync(int movieId, ReviewCreateDto dto)
    {
        if (!await unitOfWork.Movies.AnyAsync(movieId)) return null;

        var review = new Review
        {
            ReviewerName = dto.ReviewerName,
            Comment = dto.Comment,
            Rating = dto.Rating,
            MovieId = movieId
        };

        unitOfWork.Reviews.Add(review);
        await unitOfWork.CompleteAsync();

        return ToDto(review);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var review = await unitOfWork.Reviews.GetAsync(id);
        if (review is null) return false;

        unitOfWork.Reviews.Remove(review);
        await unitOfWork.CompleteAsync();
        return true;
    }

    private static ReviewDto ToDto(Review review) => new()
    {
        Id = review.Id,
        ReviewerName = review.ReviewerName,
        Comment = review.Comment,
        Rating = review.Rating
    };
}