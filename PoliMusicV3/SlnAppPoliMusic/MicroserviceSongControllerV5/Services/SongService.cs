using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Services;

// Implementación de ISongService. Es la única capa que usa el DbContext,
// que recibe por su constructor (inyección de dependencias).
public class SongService(PoliMusicDbContext db) : ISongService
{
    // Consulta de solo lectura: AsNoTracking evita el seguimiento de cambios.
    public async Task<IReadOnlyList<SongDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.Songs
            .AsNoTracking()
            .OrderBy(s => s.IdSong)
            .Select(s => new SongDto(s.IdSong, s.SongName, s.SongPath, s.Plays))
            .ToListAsync(ct);
    }

    // Consulta de solo lectura por clave primaria.
    public async Task<SongDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await db.Songs
            .AsNoTracking()
            .Where(s => s.IdSong == id)
            .Select(s => new SongDto(s.IdSong, s.SongName, s.SongPath, s.Plays))
            .FirstOrDefaultAsync(ct);
    }

    // Inserta la canción; después de SaveChangesAsync, IdSong trae el valor IDENTITY generado.
    public async Task<SongDto> CreateAsync(SongCreateDto input, CancellationToken ct = default)
    {
        var song = new Song
        {
            SongName = input.SongName.Trim(),
            SongPath = input.SongPath.Trim(),
            Plays = input.Plays
        };

        db.Songs.Add(song);
        await db.SaveChangesAsync(ct);

        return new SongDto(song.IdSong, song.SongName, song.SongPath, song.Plays);
    }

    // Carga la entidad con seguimiento para que EF detecte los cambios y genere el UPDATE.
    public async Task<bool> UpdateAsync(int id, SongUpdateDto input, CancellationToken ct = default)
    {
        var song = await db.Songs.FindAsync([id], ct);
        if (song is null)
        {
            return false;
        }

        song.SongName = input.SongName.Trim();
        song.SongPath = input.SongPath.Trim();
        song.Plays = input.Plays;

        await db.SaveChangesAsync(ct);
        return true;
    }

    // DELETE directo en SQL (ExecuteDeleteAsync), sin cargar la entidad antes.
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var deleted = await db.Songs
            .Where(s => s.IdSong == id)
            .ExecuteDeleteAsync(ct);

        return deleted > 0;
    }
}
