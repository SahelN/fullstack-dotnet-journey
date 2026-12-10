using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;

namespace MoviePresentation.Controllers;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class ReportsController(IServiceManager serviceManager) : ControllerBase
{
    [HttpGet("movies/top5pergenre")]
    public async Task<ActionResult<IEnumerable<GenreMoviesDto>>> GetMovieTop5PerGenre()
        => Ok(await serviceManager.ReportService.GetTop5MoviesPerGenreAsync());

    [HttpGet("movies/average-ratings")]
    public async Task<ActionResult<IEnumerable<GenreAverageRatingDto>>> GetAverageRatingPerGenre()
        => Ok(await serviceManager.ReportService.GetAverageRatingPerGenreAsync());

    [HttpGet("actors/most-active")]
    public async Task<ActionResult<IEnumerable<ActorMovieCountDto>>> GetMostActiveActors()
        => Ok(await serviceManager.ReportService.GetMostActiveActorsAsync());

    [HttpGet("movies/with-most-reviews")]
    public async Task<ActionResult<MovieRatingDto>> GetMovieWithMostReviews()
        => Ok(await serviceManager.ReportService.GetMovieWithMostReviewsAsync());

    [HttpGet("genres/popular")]
    public async Task<ActionResult<IEnumerable<GenreMovieCountDto>>> GetPopularGenres()
        => Ok(await serviceManager.ReportService.GetPopularGenresAsync());
}