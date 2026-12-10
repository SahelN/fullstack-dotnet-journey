using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Paging;

namespace MoviePresentation.Controllers;

[Route("api/v{version:apiVersion}")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class ReviewsController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/movies/{movieId}/reviews
    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviewsForMovie(
        int movieId,
        [FromQuery] PagingParameters parameters)
        => Ok(await serviceManager.ReviewService.GetByMovieIdAsync(movieId, parameters));

    // POST: api/movies/{movieId}/reviews
    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
        => CreatedAtAction(nameof(GetReviewsForMovie), 
            new { movieId }, 
            await serviceManager.ReviewService.CreateAsync(movieId, dto));

    // DELETE: api/reviews/{id}
    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        await serviceManager.ReviewService.DeleteAsync(id);
        return NoContent();
    }
}