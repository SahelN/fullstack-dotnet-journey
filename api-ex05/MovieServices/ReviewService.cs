using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;
using MovieCore.Paging;

namespace MovieServices;

public sealed class ReviewService(IUnitOfWork unitOfWork) : IReviewService
{
    private const int MaxReviews = 10;
    private const int MaxReviewsForOldMovies = 5;
    private const int OldMovieAgeInYears = 20;
    public async Task<PagedResult<ReviewDto>?> GetByMovieIdAsync(int movieId, PagingParameters parameters)
    {
        if (!await unitOfWork.Movies.AnyAsync(movieId)) return null;

        var paged = await unitOfWork.Reviews.GetByMovieIdAsync(movieId, parameters);
        return new PagedResult<ReviewDto>(paged.Data.Select(ToDto), paged.Meta);
    }

    public async Task<bool> HasReachedReviewLimitAsync(int movieId)
    {
        var movie = await unitOfWork.Movies.GetAsync(movieId);
        if (movie is null) return false;

        var reviewCount = await unitOfWork.Reviews.CountByMovieIdAsync(movieId);
        return reviewCount >= GetReviewLimit(movie.Year);
    }

    private static int GetReviewLimit(int? year)
    {
        var isOldMovie = year is not null && DateTime.Now.Year - year > OldMovieAgeInYears;
        return isOldMovie ? MaxReviewsForOldMovies : MaxReviews;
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