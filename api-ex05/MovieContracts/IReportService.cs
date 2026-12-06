using MovieCore.DTOs;

namespace MovieContracts;

public interface IReportService
{
    Task<IEnumerable<GenreMoviesDto>> GetTop5MoviesPerGenreAsync();
    Task<IEnumerable<GenreAverageRatingDto>> GetAverageRatingPerGenreAsync();
    Task<IEnumerable<ActorMovieCountDto>> GetMostActiveActorsAsync();
    Task<MovieRatingDto?> GetMovieWithMostReviewsAsync();
    Task<IEnumerable<GenreMovieCountDto>> GetPopularGenresAsync();
}