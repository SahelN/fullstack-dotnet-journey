using Moq;
using MovieCore.DomainContracts;
using MovieCore.Entities;
using MovieCore.Exceptions;
using MovieServices;

namespace MovieServices.Tests;

public class ActorServiceTests
{
    private readonly Mock<IMovieRepository> movies = new();
    private readonly Mock<IActorRepository> actors = new();
    private readonly Mock<IUnitOfWork> unitOfWork = new();
    private readonly ActorService sut;

    public ActorServiceTests()
    {
        unitOfWork.Setup(u => u.Movies).Returns(movies.Object);
        unitOfWork.Setup(u => u.Actors).Returns(actors.Object);
        sut = new ActorService(unitOfWork.Object);
    }

    private void ArrangeMovieWithActors(string genreName, int actorCount)
    {
        var movie = new Movie { Id = 1, Title = "Test Movie", Genre = new Genre { Name = genreName } };
        movies.Setup(r => r.GetAsync(1)).ReturnsAsync(movie);
        actors.Setup(r => r.GetAsync(2)).ReturnsAsync(new Actor { Id = 2, Name = "Tim Roth" });
        actors.Setup(r => r.IsInMovieAsync(1, 2)).ReturnsAsync(false);
        actors.Setup(r => r.CountByMovieIdAsync(1)).ReturnsAsync(actorCount);
    }

    [Fact]
    public async Task AddToMovieAsync_WhenDocumentaryHasTenActors_ThrowsBadRequest()
    {
        // Arrange
        ArrangeMovieWithActors("Documentary", 10);

        // Act + Assert
        await Assert.ThrowsAsync<BadRequestException>(() => sut.AddToMovieAsync(1, 2, "Narrator"));

        actors.Verify(r => r.AddToMovie(It.IsAny<MovieActor>()), Times.Never);
    }

    [Theory]
    [InlineData("Drama")]
    [InlineData("Crime")]
    [InlineData("Comedy")]
    public async Task AddToMovieAsync_WhenNotDocumentaryWithTenActors_AddsActor(string genreName)
    {
        // Arrange
        ArrangeMovieWithActors(genreName, 10);

        // Act
        var result = await sut.AddToMovieAsync(1, 2, "Lead");

        // Assert
        Assert.Equal("Tim Roth", result.Name);
        actors.Verify(r => r.AddToMovie(It.IsAny<MovieActor>()), Times.Once);
        unitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
    }
}