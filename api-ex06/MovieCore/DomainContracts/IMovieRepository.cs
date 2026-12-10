using MovieCore.Entities;
using MovieCore.Paging;

namespace MovieCore.DomainContracts;

public interface IMovieRepository
{
    Task<PagedResult<Movie>> GetAllAsync(MovieQueryParameters parameters);
    Task<IEnumerable<Movie>> GetListAsync(MovieFilterParameters filter);
    Task<Movie?> GetAsync(int id);
    Task<Movie?> GetWithDetailsAsync(int id);
    Task<bool> AnyAsync(int id);
    Task<bool> TitleExistsAsync(string title, int? excludeMovieId = null);
    void Add(Movie movie);
    void Update(Movie movie);
    void Remove(Movie movie);
}
