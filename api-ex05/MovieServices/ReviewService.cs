using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;
using MovieCore.Paging;

namespace MovieServices;

public sealed class ReviewService(IUnitOfWork unitOfWork) : IReviewService
{
    public async Task<PagedResult<ReviewDto>?> GetByMovieIdAsync(int movieId, PagingParameters parameters)
    {
        if (!await unitOfWork.Movies.AnyAsync(movieId)) return null;

        var paged = await unitOfWork.Reviews.GetByMovieIdAsync(movieId, parameters);
        return new PagedResult<ReviewDto>(paged.Data.Select(ToDto), paged.Meta);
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