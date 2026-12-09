using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Exceptions;

namespace MovieServices;

public sealed class ReportService(IUnitOfWork unitOfWork) : IReportService
{
    public Task<IEnumerable<GenreMoviesDto>> GetTop5MoviesPerGenreAsync()
        => unitOfWork.Reports.GetTop5MoviesPerGenreAsync();

    public Task<IEnumerable<GenreAverageRatingDto>> GetAverageRatingPerGenreAsync()
        => unitOfWork.Reports.GetAverageRatingPerGenreAsync();

    public Task<IEnumerable<ActorMovieCountDto>> GetMostActiveActorsAsync()
        => unitOfWork.Reports.GetMostActiveActorsAsync();

    public async Task<MovieRatingDto> GetMovieWithMostReviewsAsync()
        => await unitOfWork.Reports.GetMovieWithMostReviewsAsync()
            ?? throw new NotFoundException("No reviews found", "No movies with reviews found.");

    public Task<IEnumerable<GenreMovieCountDto>> GetPopularGenresAsync()
        => unitOfWork.Reports.GetPopularGenresAsync();
}