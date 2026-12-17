using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Services;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

// [ApiController] activa el enlace automático del cuerpo JSON y responde 400
// por sí solo cuando un DTO no cumple sus Data Annotations.
// [Route("api/[controller]")] produce la ruta base /api/songs.
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SongsController : ControllerBase
{
    private readonly ISongService _songService;

    // El servicio llega por el constructor (inyección de dependencias); nunca se crea con new.
    public SongsController(ISongService songService)
    {
        _songService = songService;
    }

    // GET /api/songs → 200 con la lista de canciones.
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SongDto>>> GetAll(CancellationToken ct)
    {
        var songs = await _songService.GetAllAsync(ct);
        return Ok(songs);
    }

    // GET /api/songs/{id} → 200 con la canción, o 404 si no existe.
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SongDto>> GetById(int id, CancellationToken ct)
    {
        var song = await _songService.GetByIdAsync(id, ct);
        if (song is null)
        {
            return NotFound();
        }

        return Ok(song);
    }

    // POST /api/songs → 201 con la cabecera Location (CreatedAtAction apunta a GetById).
    // Si el DTO no es válido, [ApiController] responde 400 antes de entrar aquí.
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SongDto>> Create(SongCreateDto input, CancellationToken ct)
    {
        var created = await _songService.CreateAsync(input, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.IdSong }, created);
    }

    // PUT /api/songs/{id} → 204 si se actualizó, 400 si el DTO no es válido, o 404 si no existe.
    [HttpPut("{id:int}")]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Update(int id, SongUpdateDto input, CancellationToken ct)
    {
        var updated = await _songService.UpdateAsync(id, input, ct);
        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // DELETE /api/songs/{id} → 204 si se eliminó, o 404 si no existe.
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _songService.DeleteAsync(id, ct);
        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
