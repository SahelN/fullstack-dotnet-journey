using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Paging;

namespace MoviePresentation.Controllers;

/// <summary>
/// Endpoints for reviews of movies.
/// </summary>
[Route("api/v{version:apiVersion}")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class ReviewsController(IServiceManager serviceManager) : ControllerBase
{
    /// <summary>
    /// Gets the reviews for a movie, one page at a time.
    /// </summary>
    /// <remarks>Returns 404 Not Found if no movie has the given id.</remarks>
    /// <param name="movieId">The id of the movie.</param>
    /// <param name="parameters">Page number and page size.</param>
    /// <returns>One page of reviews with paging metadata.</returns>
    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviewsForMovie(
        int movieId,
        [FromQuery] PagingParameters parameters)
        => Ok(await serviceManager.ReviewService.GetByMovieIdAsync(movieId, parameters));

    /// <summary>
    /// Adds a review to a movie.
    /// </summary>
    /// <remarks>
    /// A movie can have at most 10 reviews, or 5 if it is more than 20 years old (400 Bad Request).
    /// Returns 404 Not Found if no movie has the given id.
    /// </remarks>
    /// <param name="movieId">The id of the movie.</param>
    /// <param name="dto">The review to add.</param>
    /// <returns>The created review.</returns>
    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
        => CreatedAtAction(nameof(GetReviewsForMovie), 
            new { movieId }, 
            await serviceManager.ReviewService.CreateAsync(movieId, dto));

    /// <summary>
    /// Deletes a review.
    /// </summary>
    /// <remarks>Returns 404 Not Found if no review has the given id.</remarks>
    /// <param name="id">The id of the review to delete.</param>
    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        await serviceManager.ReviewService.DeleteAsync(id);
        return NoContent();
    }
}