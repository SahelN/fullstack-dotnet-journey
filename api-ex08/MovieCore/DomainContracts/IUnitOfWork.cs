namespace MovieCore.DomainContracts;

public interface IUnitOfWork
{
    IMovieRepository Movies { get; }
    IGenreRepository Genres { get; }
    IReviewRepository Reviews { get; }
    IActorRepository Actors { get; }
    IReportRepository Reports { get; }

    Task CompleteAsync();
}
