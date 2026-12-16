using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;

namespace MoviePresentation.Controllers;

/// <summary>
/// Read-only reports and statistics based on movies, actors, genres and reviews.
/// </summary>
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class ReportsController(IServiceManager serviceManager) : ControllerBase
{
    /// <summary>
    /// Gets the five highest rated movies in each genre.
    /// </summary>
    /// <remarks>Only movies with at least one review are included. Genres are sorted by name.</remarks>
    /// <returns>One entry per genre with up to five movies.</returns>
    [HttpGet("movies/top5pergenre")]
    public async Task<ActionResult<IEnumerable<GenreMoviesDto>>> GetMovieTop5PerGenre()
        => Ok(await serviceManager.ReportService.GetTop5MoviesPerGenreAsync());

    /// <summary>
    /// Gets the average review rating for each genre.
    /// </summary>
    /// <remarks>Only genres with reviewed movies are included, highest average first.</remarks>
    /// <returns>One entry per genre with its average rating.</returns>
    [HttpGet("movies/average-ratings")]
    public async Task<ActionResult<IEnumerable<GenreAverageRatingDto>>> GetAverageRatingPerGenre()
        => Ok(await serviceManager.ReportService.GetAverageRatingPerGenreAsync());

    /// <summary>
    /// Gets the actor or actors who appear in the most movies.
    /// </summary>
    /// <remarks>If several actors share the highest count, all of them are returned.</remarks>
    /// <returns>The most active actors and their movie count.</returns>
    [HttpGet("actors/most-active")]
    public async Task<ActionResult<IEnumerable<ActorMovieCountDto>>> GetMostActiveActors()
        => Ok(await serviceManager.ReportService.GetMostActiveActorsAsync());

    /// <summary>
    /// Gets the movie with the most reviews.
    /// </summary>
    /// <remarks>Returns 404 Not Found if no movie has any reviews.</remarks>
    /// <returns>The movie with its average rating and number of reviews.</returns>
    [HttpGet("movies/with-most-reviews")]
    public async Task<ActionResult<MovieRatingDto>> GetMovieWithMostReviews()
        => Ok(await serviceManager.ReportService.GetMovieWithMostReviewsAsync());

    /// <summary>
    /// Gets all genres sorted by number of movies, most movies first.
    /// </summary>
    /// <returns>One entry per genre with its movie count.</returns>
    [HttpGet("genres/popular")]
    public async Task<ActionResult<IEnumerable<GenreMovieCountDto>>> GetPopularGenres()
        => Ok(await serviceManager.ReportService.GetPopularGenresAsync());
}