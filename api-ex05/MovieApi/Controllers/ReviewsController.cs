using Microsoft.AspNetCore.Mvc;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;

namespace MovieApi.Controllers;

[Route("api")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ReviewsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/movies/{movieId}/reviews
    [HttpGet("movies/{movieId}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviewsForMovie(int movieId)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
        {
            return NotFound($"Movie with id {movieId} does not exist.");
        }

        var reviews = await _unitOfWork.Reviews.GetByMovieIdAsync(movieId);

        var dtos = reviews.Select(r => new ReviewDto
        {
            Id = r.Id,
            ReviewerName = r.ReviewerName,
            Comment = r.Comment,
            Rating = r.Rating
        });

        return Ok(dtos);
    }

    // POST: api/movies/{movieId}/reviews
    [HttpPost("movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReview(int movieId, ReviewCreateDto dto)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
        {
            return NotFound($"Movie with id {movieId} does not exist.");
        }

        var review = new Review
        {
            ReviewerName = dto.ReviewerName,
            Comment = dto.Comment,
            Rating = dto.Rating,
            MovieId = movieId
        };

        _unitOfWork.Reviews.Add(review);
        await _unitOfWork.CompleteAsync();

        var result = new ReviewDto
        {
            Id = review.Id,
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating
        };

        return CreatedAtAction(nameof(GetReviewsForMovie), new { movieId }, result);
    }

    // DELETE: api/reviews/{id}
    [HttpDelete("reviews/{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _unitOfWork.Reviews.GetAsync(id);

        if (review is null)
        {
            return NotFound();
        }

        _unitOfWork.Reviews.Remove(review);
        await _unitOfWork.CompleteAsync();

        return NoContent();
    }
}