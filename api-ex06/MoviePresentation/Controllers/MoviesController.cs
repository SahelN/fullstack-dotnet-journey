using Asp.Versioning;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using MovieContracts;
using MovieCore.DTOs;
using MovieCore.Paging;

namespace MoviePresentation.Controllers;

[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[ApiVersion("1.0")]
[ApiVersion("2.0")]
public class MoviesController(IServiceManager serviceManager) : ControllerBase
{
    // GET: api/v1/movies
    [HttpGet]
    [MapToApiVersion("1.0")]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMoviesV1(
        [FromQuery] MovieFilterParameters filter)
        => Ok(await serviceManager.MovieService.GetListAsync(filter));

    // GET: api/v2/movies
    [HttpGet]
    [MapToApiVersion("2.0")]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMoviesV2(
        [FromQuery] MovieQueryParameters parameters)
        => Ok(await serviceManager.MovieService.GetAllAsync(parameters));

    // GET: api/movies/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
        => Ok(await serviceManager.MovieService.GetAsync(id));

    // GET: api/movies/{id}/details
    [HttpGet("{id}/details")]
    public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        => Ok(await serviceManager.MovieService.GetDetailsAsync(id));

    // PUT: api/movies/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
    {
        await serviceManager.MovieService.UpdateAsync(id, dto);
        return NoContent();
    }

    // POST: api/movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
    {
        var created = await serviceManager.MovieService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetMovie), new { id = created.Id }, created);
    }

    // DELETE: api/movies/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        await serviceManager.MovieService.DeleteAsync(id);
        return NoContent();
    }

    // PATCH: api/movies/{id}
    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchMovie(int id, JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        var dto = await serviceManager.MovieService.GetForPatchAsync(id);

        patchDocument.ApplyTo(dto, error =>
            ModelState.AddModelError(error.AffectedObject?.GetType().Name ?? "Patch", error.ErrorMessage));

        if (!ModelState.IsValid || !TryValidateModel(dto))
            return ValidationProblem(ModelState);

        await serviceManager.MovieService.PatchAsync(id, dto);
        return NoContent();
    }
}