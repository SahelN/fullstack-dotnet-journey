using Microsoft.EntityFrameworkCore;
using MovieCore.DomainContracts;
using MovieCore.Entities;

namespace MovieData.Repositories;

public sealed class GenreRepository(MovieContext context) : IGenreRepository
{
    public async Task<bool> AnyAsync(int id)
    {
        return await context.Genres.AnyAsync(g => g.Id == id);
    }
    public async Task<Genre?> GetAsync(int id)
    {
        return await context.Genres.FirstOrDefaultAsync(g => g.Id == id);
    }
}
