namespace MovieCore.DomainContracts;

public interface IGenreRepository
{
    Task<bool> AnyAsync(int id);
}