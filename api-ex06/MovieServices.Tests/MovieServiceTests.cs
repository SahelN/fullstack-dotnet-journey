using Moq;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;
using MovieCore.Exceptions;
using MovieServices;

namespace MovieServices.Tests;

public class MovieServiceTests
{
    private readonly Mock<IMovieRepository> movies = new();
    private readonly Mock<IGenreRepository> genres = new();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly MovieService sut;

    public MovieServiceTests()
    {
        unitOfWork.Setup(u => u.Movies).Returns(movies.Object);
        unitOfWork.Setup(u => u.Genres).Returns(genres.Object);
        sut = new MovieService(unitOfWork.Object);
    }

    [Fact]
    public async Task CreateAsync_WhenTitleAlreadyExists_ThrowsConflict()
    {
        // Arrange
        var dto = new MovieCreateDto { Title = "Pulp Fiction", Year = 1994, Duration = 154, GenreId = 1 };
        genres.Setup(r => r.AnyAsync(1)).ReturnsAsync(true);
        movies.Setup(r => r.TitleExistsAsync("Pulp Fiction", null)).ReturnsAsync(true);

        // Act + Assert
        await Assert.ThrowsAsync<ConflictException>(() => sut.CreateAsync(dto));

        movies.Verify(r => r.Add(It.IsAny<Movie>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_WhenGenreDoesNotExist_ThrowsBadRequest()
    {
        // Arrange
        var dto = new MovieCreateDto { Title = "New Movie", Year = 2020, Duration = 120, GenreId = 9999 };
        genres.Setup(r => r.AnyAsync(9999)).ReturnsAsync(false);

        // Act + Assert
        await Assert.ThrowsAsync<BadRequestException>(() => sut.CreateAsync(dto));
    }

    [Fact]
    public async Task GetAsync_WhenMovieDoesNotExist_ThrowsMovieNotFound()
    {
        // Arrange
        movies.Setup(r => r.GetAsync(9999)).ReturnsAsync((Movie?)null);

        // Act + Assert
        await Assert.ThrowsAsync<MovieNotFoundException>(() => sut.GetAsync(9999));
    }
}