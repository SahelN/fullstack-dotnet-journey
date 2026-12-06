using Microsoft.AspNetCore.Mvc;
using MovieCore.DomainContracts;
using MovieCore.DTOs;

namespace MovieApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ReportsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/reports/movies/top5pergenre
    [HttpGet("movies/top5pergenre")]
    public async Task<ActionResult<IEnumerable<GenreMoviesDto>>> GetMovieTop5PerGenre()
    {
        var result = await _unitOfWork.Reports.GetTop5MoviesPerGenreAsync();
        return Ok(result);
    }

    // GET: api/reports/movies/average-ratings
    [HttpGet("movies/average-ratings")]
    public async Task<ActionResult<IEnumerable<GenreAverageRatingDto>>> GetAverageRatingPerGenre()
    {
        var result = await _unitOfWork.Reports.GetAverageRatingPerGenreAsync();
        return Ok(result);
    }

    // GET: api/reports/actors/most-active
    [HttpGet("actors/most-active")]
    public async Task<ActionResult<IEnumerable<ActorMovieCountDto>>> GetMostActiveActors()
    {
        var result = await _unitOfWork.Reports.GetMostActiveActorsAsync();
        return Ok(result);
    }

    // GET: api/reports/movies/with-most-reviews
    [HttpGet("movies/with-most-reviews")]
    public async Task<ActionResult<MovieRatingDto>> GetMovieWithMostReviews()
    {
        var result = await _unitOfWork.Reports.GetMovieWithMostReviewsAsync();

        if (result is null)
        {
            return NotFound("No movies with reviews found.");
        }

        return Ok(result);
    }

    // GET: api/reports/genres/popular
    [HttpGet("genres/popular")]
    public async Task<ActionResult<IEnumerable<GenreMovieCountDto>>> GetPopularGenres()
    {
        var result = await _unitOfWork.Reports.GetPopularGenresAsync();
        return Ok(result);
    }
}