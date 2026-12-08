using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;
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

    public async Task<ActorDto?> GetAsync(int id)
    {
        var actor = await unitOfWork.Actors.GetAsync(id);
        return actor is null ? null : ToDto(actor);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await unitOfWork.Actors.GetAsync(id) is not null;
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

    public async Task<bool> UpdateAsync(int id, ActorUpdateDto dto)
    {
        var actor = await unitOfWork.Actors.GetAsync(id);
        if (actor is null) return false;

        actor.Name = dto.Name;
        actor.BirthYear = dto.BirthYear;

        await unitOfWork.CompleteAsync();
        return true;
    }

    public Task<bool> IsInMovieAsync(int movieId, int actorId)
        => unitOfWork.Actors.IsInMovieAsync(movieId, actorId);

    public async Task<bool> HasReachedActorLimitAsync(int movieId)
    {
        var movie = await unitOfWork.Movies.GetAsync(movieId);
        if (movie is null) return false;

        if (movie.Genre.Name != DocumentaryGenre) return false;

        var actorCount = await unitOfWork.Actors.CountByMovieIdAsync(movieId);
        return actorCount >= MaxActorsForDocumentary;
    }

    public async Task<MovieActorDto> AddToMovieAsync(int movieId, int actorId, string role)
    {
        var actor = await unitOfWork.Actors.GetAsync(actorId);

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
            Name = actor!.Name,
            Role = role
        };
    }

    private static ActorDto ToDto(Actor actor) => new()
    {
        Id = actor.Id,
        Name = actor.Name,
        BirthYear = actor.BirthYear
    };
}