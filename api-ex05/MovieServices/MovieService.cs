using MovieContracts;
using MovieCore.DomainContracts;
using MovieCore.DTOs;
using MovieCore.Entities;
using MovieCore.Paging;

namespace MovieServices;

public sealed class MovieService(IUnitOfWork unitOfWork) : IMovieService
{
    private const string DocumentaryGenre = "Documentary";
    private const decimal MaxDocumentaryBudget = 1_000_000m;
    public async Task<PagedResult<MovieDto>> GetAllAsync(MovieQueryParameters parameters)
    {
        var paged = await unitOfWork.Movies.GetAllAsync(parameters);
        return new PagedResult<MovieDto>(paged.Data.Select(ToDto), paged.Meta);
    }

    public async Task<MovieDto?> GetAsync(int id)
    {
        var movie = await unitOfWork.Movies.GetAsync(id);
        return movie is null ? null : ToDto(movie);
    }

    public async Task<MovieDetailDto?> GetDetailsAsync(int id)
    {
        var movie = await unitOfWork.Movies.GetWithDetailsAsync(id);
        if (movie is null) return null;

        return new MovieDetailDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            Genre = movie.Genre?.Name,
            Synopsis = movie.MovieDetails?.Synopsis,
            Language = movie.MovieDetails?.Language,
            Budget = movie.MovieDetails?.Budget,
            Reviews = movie.Reviews
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Comment = r.Comment,
                    Rating = r.Rating
                })
                .ToList(),
            Actors = movie.MovieActors
                .Select(ma => new MovieActorDto
                {
                    ActorId = ma.Actor.Id,
                    Name = ma.Actor.Name,
                    Role = ma.Role
                })
                .ToList()
        };
    }

    public Task<bool> ExistsAsync(int id) => unitOfWork.Movies.AnyAsync(id);

    public Task<bool> GenreExistsAsync(int genreId) => unitOfWork.Genres.AnyAsync(genreId);

    public Task<bool> TitleExistsAsync(string title, int? excludeMovieId = null)
        => unitOfWork.Movies.TitleExistsAsync(title, excludeMovieId);

    public async Task<MovieDto> CreateAsync(MovieCreateDto dto)
    {
        var movie = new Movie
        {
            Title = dto.Title,
            Year = dto.Year,
            Duration = dto.Duration,
            GenreId = dto.GenreId!.Value
        };

        unitOfWork.Movies.Add(movie);
        await unitOfWork.CompleteAsync();

        var created = await unitOfWork.Movies.GetAsync(movie.Id);
        return ToDto(created!);
    }

    public async Task UpdateAsync(int id, MovieUpdateDto dto)
    {
        var movie = await unitOfWork.Movies.GetAsync(id);
        if (movie is null) return;

        movie.Title = dto.Title;
        movie.Year = dto.Year;
        movie.Duration = dto.Duration;
        movie.GenreId = dto.GenreId!.Value;

        await unitOfWork.CompleteAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await unitOfWork.Movies.GetAsync(id);
        if (movie is null) return false;

        unitOfWork.Movies.Remove(movie);
        await unitOfWork.CompleteAsync();
        return true;
    }

    public async Task<MoviePatchDto?> GetForPatchAsync(int id)
    {
        var movie = await unitOfWork.Movies.GetWithDetailsAsync(id);
        if (movie is null) return null;

        return new MoviePatchDto
        {
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration,
            GenreId = movie.GenreId,
            Synopsis = movie.MovieDetails?.Synopsis,
            Language = movie.MovieDetails?.Language,
            Budget = movie.MovieDetails?.Budget
        };
    }

    public async Task<bool> ExceedsDocumentaryBudgetAsync(int genreId, decimal? budget)
    {
        if (budget is null) return false;

        var genre = await unitOfWork.Genres.GetAsync(genreId);
        return genre?.Name == DocumentaryGenre && budget > MaxDocumentaryBudget;
    }

    public async Task PatchAsync(int id, MoviePatchDto dto)
    {
        var movie = await unitOfWork.Movies.GetWithDetailsAsync(id);
        if (movie is null) return;

        movie.Title = dto.Title;
        movie.Year = dto.Year;
        movie.Duration = dto.Duration;
        movie.GenreId = dto.GenreId!.Value;

        var hasDetails = dto.Synopsis is not null || dto.Language is not null || dto.Budget is not null;

        if (movie.MovieDetails is null && hasDetails)
            movie.MovieDetails = new MovieDetails();

        if (movie.MovieDetails is not null)
        {
            movie.MovieDetails.Synopsis = dto.Synopsis ?? string.Empty;
            movie.MovieDetails.Language = dto.Language ?? string.Empty;
            movie.MovieDetails.Budget = dto.Budget ?? 0;
        }

        await unitOfWork.CompleteAsync();
    }

    private static MovieDto ToDto(Movie movie) => new()
    {
        Id = movie.Id,
        Title = movie.Title,
        Year = movie.Year,
        Duration = movie.Duration,
        Genre = movie.Genre?.Name
    };
}