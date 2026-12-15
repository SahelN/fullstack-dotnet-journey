using MovieCore.DTOs;

namespace MovieCore.DomainContracts;

public interface IReportRepository
{
    Task<IEnumerable<GenreMoviesDto>> GetTop5MoviesPerGenreAsync();
    Task<IEnumerable<GenreAverageRatingDto>> GetAverageRatingPerGenreAsync();
    Task<IEnumerable<ActorMovieCountDto>> GetMostActiveActorsAsync();
    Task<MovieRatingDto?> GetMovieWithMostReviewsAsync();
    Task<IEnumerable<GenreMovieCountDto>> GetPopularGenresAsync();
}