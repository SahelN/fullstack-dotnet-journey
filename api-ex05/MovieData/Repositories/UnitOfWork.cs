using MovieCore.DomainContracts;

namespace MovieData.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly MovieContext _context;
    public IMovieRepository Movies { get; }
    public IGenreRepository Genres { get; }
    public IReviewRepository Reviews { get; }
    public IActorRepository Actors { get; }
    public IReportRepository Reports { get; }

    public UnitOfWork(MovieContext context)
    {
        _context = context;
        Movies = new MovieRepository(context);
        Genres = new GenreRepository(context);
        Reviews = new ReviewRepository(context);
        Actors = new ActorRepository(context);
        Reports = new ReportRepository(context);
    }

    public async Task CompleteAsync()
    {
        await _context.SaveChangesAsync();
    }
}
