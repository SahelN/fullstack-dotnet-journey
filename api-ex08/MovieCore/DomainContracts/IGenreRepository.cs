using MovieCore.Entities;

namespace MovieCore.DomainContracts;

public interface IGenreRepository
{
    Task<bool> AnyAsync(int id);
    Task<Genre?> GetAsync(int id);
}