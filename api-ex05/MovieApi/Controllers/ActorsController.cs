using Microsoft.AspNetCore.Mvc;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;

namespace MovieApi.Controllers;

[Route("api")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ActorsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/actors
    [HttpGet("actors")]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
    {
        var actors = await _unitOfWork.Actors.GetAllAsync();

        var dtos = actors.Select(a => new ActorDto
        {
            Id = a.Id,
            Name = a.Name,
            BirthYear = a.BirthYear
        });

        return Ok(dtos);
    }

    // GET: api/actors/{id}
    [HttpGet("actors/{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actor = await _unitOfWork.Actors.GetAsync(id);

        if (actor is null)
        { 
            return NotFound();
        }

        var dto = new ActorDto
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };

        return Ok(dto);
    }

    // POST: api/actors
    [HttpPost("actors")]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto dto)
    {
        var actor = new Actor
        {
            Name = dto.Name,
            BirthYear = dto.BirthYear
        };

        _unitOfWork.Actors.Add(actor);
        await _unitOfWork.CompleteAsync();

        var result = new ActorDto
        {
            Id = actor.Id,
            Name = actor.Name,
            BirthYear = actor.BirthYear
        };

        return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, result);
    }

    // PUT: api/actors/{id}
    [HttpPut("actors/{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto dto)
    {
        var actor = await _unitOfWork.Actors.GetAsync(id);

        if (actor is null)
        {
            return NotFound();
        }

        actor.Name = dto.Name;
        actor.BirthYear = dto.BirthYear;

        await _unitOfWork.CompleteAsync();
        return NoContent();
    }

    // POST: api/movies/{movieId}/actors/{actorId}
    [HttpPost("movies/{movieId}/actors/{actorId}")]
    public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
        {
            return NotFound($"Movie with id {movieId} does not exist.");
        }

        var actor = await _unitOfWork.Actors.GetAsync(actorId);

        if (actor is null)
        {
            return NotFound($"Actor with id {actorId} does not exist.");
        }

        if (await _unitOfWork.Actors.IsInMovieAsync(movieId, actorId))
        {
            return Conflict($"Actor {actorId} is already in movie {movieId}.");
        }

        var movieActor = new MovieActor
        {
            MovieId = movieId,
            ActorId = actorId,
            Role = string.Empty
        };

        _unitOfWork.Actors.AddToMovie(movieActor); 
        await _unitOfWork.CompleteAsync();

        return NoContent();
    }

    // POST: api/movies/{movieId}/actors
    [HttpPost("movies/{movieId}/actors")]
    public async Task<ActionResult<MovieActorDto>> AddActorToMovieWithRole(int movieId, MovieActorCreateDto dto)
    {
        if (!await _unitOfWork.Movies.AnyAsync(movieId))
        {
            return NotFound($"Movie with id {movieId} does not exist.");
        }

        var actor = await _unitOfWork.Actors.GetAsync(dto.ActorId!.Value);

        if (actor is null)
        {
            return NotFound($"Actor with id {dto.ActorId} does not exist.");
        }

        if (await _unitOfWork.Actors.IsInMovieAsync(movieId, actor.Id))
        {
            return Conflict($"Actor {dto.ActorId} is already in movie {movieId}.");
        }

        var movieActor = new MovieActor
        {
            MovieId = movieId,
            ActorId = actor.Id,
            Role = dto.Role
        };

        _unitOfWork.Actors.AddToMovie(movieActor);
        await _unitOfWork.CompleteAsync();

        var result = new MovieActorDto
        {
            ActorId = actor.Id,
            Name = actor.Name,
            Role = movieActor.Role
        };

        return Created($"/api/movies/{movieId}/details", result);
    }
}