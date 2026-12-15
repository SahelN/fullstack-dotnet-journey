using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;
using MovieCore.Exceptions;
using MovieCore.Paging;

namespace MovieServices;

public sealed class ActorService(IUnitOfWork unitOfWork) : IActorService
{
    private const string DocumentaryGenre = "Documentary";
    private const int MaxActorsForDocumentary = 10;

    public async Task<PagedResult<ActorDto>> GetAllAsync(PagingParameters parameters)
    {
        var paged = await unitOfWork.Actors.GetAllAsync(parameters);
        return new PagedResult<ActorDto>(paged.Data.Select(ToDto), paged.Meta);
    }

    public async Task<ActorDto> GetAsync(int id)
    {
        var actor = await GetActorOrThrowAsync(id);
        return ToDto(actor);
    }

    public async Task<ActorDto> CreateAsync(ActorCreateDto dto)
    {
        var actor = new Actor
        {
            Name = dto.Name,
            BirthYear = dto.BirthYear
        };

        unitOfWork.Actors.Add(actor);
        await unitOfWork.CompleteAsync();

        return ToDto(actor);
    }

    public async Task UpdateAsync(int id, ActorUpdateDto dto)
    {
        var actor = await GetActorOrThrowAsync(id);

        actor.Name = dto.Name;
        actor.BirthYear = dto.BirthYear;

        await unitOfWork.CompleteAsync();
    }

    public async Task<MovieActorDto> AddToMovieAsync(int movieId, int actorId, string role)
    {
        var movie = await unitOfWork.Movies.GetAsync(movieId)
            ?? throw new MovieNotFoundException(movieId);

        var actor = await GetActorOrThrowAsync(actorId);

        await EnsureActorNotInMovieAsync(movieId, actorId);
        await EnsureActorLimitNotReachedAsync(movie);

        var movieActor = new MovieActor
        {
            MovieId = movieId,
            ActorId = actorId,
            Role = role
        };

        unitOfWork.Actors.AddToMovie(movieActor);
        await unitOfWork.CompleteAsync();

        return new MovieActorDto
        {
            ActorId = actorId,
            Name = actor.Name,
            Role = role
        };
    }

    private async Task<Actor> GetActorOrThrowAsync(int id)
        => await unitOfWork.Actors.GetAsync(id) ?? throw new ActorNotFoundException(id);

    private async Task EnsureActorNotInMovieAsync(int movieId, int actorId)
    {
        if (await unitOfWork.Actors.IsInMovieAsync(movieId, actorId))
            throw new ConflictException(
                "Actor already in movie",
                $"Actor {actorId} is already in movie {movieId}.");
    }

    private async Task EnsureActorLimitNotReachedAsync(Movie movie)
    {
        if (movie.Genre.Name != DocumentaryGenre) return;

        var actorCount = await unitOfWork.Actors.CountByMovieIdAsync(movie.Id);
        if (actorCount >= MaxActorsForDocumentary)
            throw new BadRequestException(
                "Actor limit reached",
                $"Movie with id {movie.Id} is a documentary and can have at most {MaxActorsForDocumentary} actors.");
    }

    private static ActorDto ToDto(Actor actor) => new()
    {
        Id = actor.Id,
        Name = actor.Name,
        BirthYear = actor.BirthYear
    };
}