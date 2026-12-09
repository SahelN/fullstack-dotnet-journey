using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Paging;

namespace MoviePresentation.Controllers;

[Route("api")]
[ApiController]
public class ReviewsController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/movies/{movieId}/reviews
    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviewsForMovie(
        int movieId,
        [FromQuery] PagingParameters parameters)
    {
        var reviews = await serviceManager.ReviewService.GetByMovieIdAsync(movieId, parameters);

        if (reviews is null)
            return NotFound($"Movie with id {movieId} does not exist.");

        return Ok(reviews);
    }

    // POST: api/movies/{movieId}/reviews
    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
    {
        if (await serviceManager.ReviewService.HasReachedReviewLimitAsync(movieId))
            return Problem(
                title: "Review limit reached",
                detail: $"Movie with id {movieId} has reached its maximum number of reviews. Movies older than 20 years can have at most 5 reviews, other movies at most 10.",
                statusCode: StatusCodes.Status400BadRequest);

        var created = await serviceManager.ReviewService.CreateAsync(movieId, dto);

        if (created is null)
            return NotFound($"Movie with id {movieId} does not exist.");

        return CreatedAtAction(nameof(GetReviewsForMovie), new { movieId }, created);
    }

    // DELETE: api/reviews/{id}
    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var deleted = await serviceManager.ReviewService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}