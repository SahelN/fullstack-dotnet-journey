using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;

namespace MovieServices;

public sealed class ReportService(IUnitOfWork unitOfWork) : IReportService
{
    public Task<IEnumerable<GenreMoviesDto>> GetTop5MoviesPerGenreAsync()
        => unitOfWork.Reports.GetTop5MoviesPerGenreAsync();

    public Task<IEnumerable<GenreAverageRatingDto>> GetAverageRatingPerGenreAsync()
        => unitOfWork.Reports.GetAverageRatingPerGenreAsync();

    public Task<IEnumerable<ActorMovieCountDto>> GetMostActiveActorsAsync()
        => unitOfWork.Reports.GetMostActiveActorsAsync();

    public Task<MovieRatingDto?> GetMovieWithMostReviewsAsync()
        => unitOfWork.Reports.GetMovieWithMostReviewsAsync();

    public Task<IEnumerable<GenreMovieCountDto>> GetPopularGenresAsync()
        => unitOfWork.Reports.GetPopularGenresAsync();
}