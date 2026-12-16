using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;
using MovieCore.Exceptions;
using MovieCore.Paging;

namespace MovieServices;

public sealed class ReviewService(IUnitOfWork unitOfWork) : IReviewService
{
    private const int MaxReviews = 10;
    private const int MaxReviewsForOldMovies = 5;
    private const int OldMovieAgeInYears = 20;

    public async Task<PagedResult<ReviewDto>> GetByMovieIdAsync(int movieId, PagingParameters parameters)
    {
        await EnsureMovieExistsAsync(movieId);

        var paged = await unitOfWork.Reviews.GetByMovieIdAsync(movieId, parameters);
        return new PagedResult<ReviewDto>(paged.Data.Select(ToDto), paged.Meta);
    }

    public async Task<ReviewDto> CreateAsync(int movieId, ReviewCreateDto dto)
    {
        var movie = await unitOfWork.Movies.GetAsync(movieId)
            ?? throw new MovieNotFoundException(movieId);

        await EnsureReviewLimitNotReachedAsync(movie);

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

    public async Task DeleteAsync(int id)
    {
        var review = await unitOfWork.Reviews.GetAsync(id)
            ?? throw new ReviewNotFoundException(id);

        unitOfWork.Reviews.Remove(review);
        await unitOfWork.CompleteAsync();
    }

    private async Task EnsureMovieExistsAsync(int movieId)
    {
        if (!await unitOfWork.Movies.AnyAsync(movieId))
            throw new MovieNotFoundException(movieId);
    }

    private async Task EnsureReviewLimitNotReachedAsync(Movie movie)
    {
        var reviewCount = await unitOfWork.Reviews.CountByMovieIdAsync(movie.Id);
        var limit = GetReviewLimit(movie.Year);

        if (reviewCount >= limit)
            throw new BadRequestException(
                "Review limit reached",
                $"Movie with id {movie.Id} has reached its maximum number of reviews. Movies older than {OldMovieAgeInYears} years can have at most {MaxReviewsForOldMovies} reviews, other movies at most {MaxReviews}.");
    }

    private static int GetReviewLimit(int? year)
    {
        var isOldMovie = year is not null && DateTime.Now.Year - year > OldMovieAgeInYears;
        return isOldMovie ? MaxReviewsForOldMovies : MaxReviews;
    }

    private static ReviewDto ToDto(Review review) => new()
    {
        Id = review.Id,
        ReviewerName = review.ReviewerName,
        Comment = review.Comment,
        Rating = review.Rating
    };
}