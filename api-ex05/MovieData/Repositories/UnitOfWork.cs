using MovieCore.DomainContracts;

namespace MovieData.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly MovieContext _context;
    public IMovieRepository Movies { get; }
    public IGenreRepository Genres { get; }

    public UnitOfWork(MovieContext context) 
    { 
        _context = context;
        Movies = new MovieRepository(context);
        Genres = new GenreRepository(context);
    }
         
    public async Task CompleteAsync()
    {
        await _context.SaveChangesAsync();
    }
}
