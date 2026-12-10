using Moq;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;
using MovieCore.Exceptions;

namespace MovieServices.Tests;

public class ReviewServiceTests
{
    private readonly Mock<IMovieRepository> movies = new();
    private readonly Mock<IReviewRepository> reviews = new();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly ReviewService sut;

    private readonly ReviewCreateDto validReview = new()
    {
        ReviewerName = "Anna",
        Comment = "Great movie",
        Rating = 5
    };

    public ReviewServiceTests()
    {
        unitOfWork.Setup(u => u.Movies).Returns(movies.Object);
        unitOfWork.Setup(u => u.Reviews).Returns(reviews.Object);
        sut = new ReviewService(unitOfWork.Object);
    }

    [Fact]
    public async Task CreateAsync_WhenOldMovieHasFiveReviews_ThrowsBadRequest()
    {
        // Arrange
        var oldMovie = new Movie { Id = 1, Title = "Old Movie", Year = DateTime.Now.Year - 30 };
        movies.Setup(r => r.GetAsync(1)).ReturnsAsync(oldMovie);
        reviews.Setup(r => r.CountByMovieIdAsync(1)).ReturnsAsync(5);

        // Act + Assert
        await Assert.ThrowsAsync<BadRequestException>(() => sut.CreateAsync(1, validReview));

        reviews.Verify(r => r.Add(It.IsAny<Review>()), Times.Never);
        unitOfWork.Verify(u => u.CompleteAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenNewMovieHasFiveReviews_AddsReview()
    {
        // Arrange
        var newMovie = new Movie { Id = 1, Title = "New Movie", Year = DateTime.Now.Year - 2 };
        movies.Setup(r => r.GetAsync(1)).ReturnsAsync(newMovie);
        reviews.Setup(r => r.CountByMovieIdAsync(1)).ReturnsAsync(5);

        // Act
        var result = await sut.CreateAsync(1, validReview);

        // Assert
        Assert.Equal("Anna", result.ReviewerName);
        reviews.Verify(r => r.Add(It.IsAny<Review>()), Times.Once);
        unitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenMovieDoesNotExist_ThrowsMovieNotFound()
    {
        // Arrange
        movies.Setup(r => r.GetAsync(9999)).ReturnsAsync((Movie?)null);

        // Act + Assert
        await Assert.ThrowsAsync<MovieNotFoundException>(() => sut.CreateAsync(9999, validReview));
    }
}
