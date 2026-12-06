using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;

namespace MovieData.Repositories;

public sealed class GenreRepository(MovieContext context) : IGenreRepository
{
    public async Task<bool> AnyAsync(int id)
    {
        return await context.Genres.AnyAsync(g => g.Id == id);
    }
}
