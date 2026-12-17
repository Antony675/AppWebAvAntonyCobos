using System.ComponentModel.DataAnnotations;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Dtos;
using MicroserviceSongV5.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Endpoints;

// Endpoints CRUD de canciones, separados de Program.cs.
public static class SongEndpoints
{
    // Nombre de la ruta GET por id; POST lo usa para armar la cabecera Location.
    private const string GetSongByIdRouteName = "GetSongById";

    public static IEndpointRouteBuilder MapSongEndpoints(this IEndpointRouteBuilder routes)
    {
        // Grupo común: todas las rutas cuelgan de /api/songs y comparten la etiqueta de Swagger.
        var group = routes.MapGroup("/api/songs")
            .WithTags("Songs");

        // GET /api/songs → 200 con la lista de canciones.
        group.MapGet("/", GetAllAsync)
            .WithName("GetAllSongs")
            .WithSummary("Lista todas las canciones");

        // GET /api/songs/{id} → 200 con la canción, o 404 si no existe.
        group.MapGet("/{id:int}", GetByIdAsync)
            .WithName(GetSongByIdRouteName)
            .WithSummary("Obtiene una canción por su ID");

        // POST /api/songs → 201 con Location, o 400 si la validación falla.
        group.MapPost("/", CreateAsync)
            .WithName("CreateSong")
            .WithSummary("Crea una canción");

        // PUT /api/songs/{id} → 204, 400 si la validación falla, o 404 si no existe.
        group.MapPut("/{id:int}", UpdateAsync)
            .WithName("UpdateSong")
            .WithSummary("Actualiza una canción");

        // DELETE /api/songs/{id} → 204, o 404 si no existe.
        group.MapDelete("/{id:int}", DeleteAsync)
            .WithName("DeleteSong")
            .WithSummary("Elimina una canción");

        return routes;
    }

    // Consulta de solo lectura: AsNoTracking evita el seguimiento de cambios.
    private static async Task<Ok<List<SongDto>>> GetAllAsync(PoliMusicDbContext db, CancellationToken ct)
    {
        var songs = await db.Songs
            .AsNoTracking()
            .OrderBy(s => s.IdSong)
            .Select(s => new SongDto(s.IdSong, s.SongName, s.SongPath, s.Plays))
            .ToListAsync(ct);

        return TypedResults.Ok(songs);
    }

    // Consulta de solo lectura por clave primaria.
    private static async Task<Results<Ok<SongDto>, NotFound>> GetByIdAsync(
        int id, PoliMusicDbContext db, CancellationToken ct)
    {
        var song = await db.Songs
            .AsNoTracking()
            .Where(s => s.IdSong == id)
            .Select(s => new SongDto(s.IdSong, s.SongName, s.SongPath, s.Plays))
            .FirstOrDefaultAsync(ct);

        return song is null ? TypedResults.NotFound() : TypedResults.Ok(song);
    }

    // Inserta una canción nueva; SQL Server asigna ID_SONG.
    private static async Task<Results<CreatedAtRoute<SongDto>, ValidationProblem>> CreateAsync(
        SongCreateDto input, PoliMusicDbContext db, CancellationToken ct)
    {
        // Validación del DTO: campos obligatorios y longitudes máximas.
        if (!TryValidate(input, out var errors))
        {
            return TypedResults.ValidationProblem(errors, title: "Los datos de la canción no son válidos.");
        }

        var song = new Song
        {
            SongName = input.SongName.Trim(),
            SongPath = input.SongPath.Trim(),
            Plays = input.Plays
        };

        db.Songs.Add(song);
        await db.SaveChangesAsync(ct);

        // 201 Created con la cabecera Location apuntando a GET /api/songs/{id}.
        var result = new SongDto(song.IdSong, song.SongName, song.SongPath, song.Plays);
        return TypedResults.CreatedAtRoute(result, GetSongByIdRouteName, new { id = song.IdSong });
    }

    // Actualiza una canción existente. La entidad se carga con seguimiento para poder guardar cambios.
    private static async Task<Results<NoContent, NotFound, ValidationProblem>> UpdateAsync(
        int id, SongUpdateDto input, PoliMusicDbContext db, CancellationToken ct)
    {
        if (!TryValidate(input, out var errors))
        {
            return TypedResults.ValidationProblem(errors, title: "Los datos de la canción no son válidos.");
        }

        var song = await db.Songs.FindAsync([id], ct);
        if (song is null)
        {
            return TypedResults.NotFound();
        }

        song.SongName = input.SongName.Trim();
        song.SongPath = input.SongPath.Trim();
        song.Plays = input.Plays;

        await db.SaveChangesAsync(ct);
        return TypedResults.NoContent();
    }

    // Elimina una canción con un DELETE directo en SQL (ExecuteDeleteAsync), sin cargarla antes.
    private static async Task<Results<NoContent, NotFound>> DeleteAsync(
        int id, PoliMusicDbContext db, CancellationToken ct)
    {
        var deleted = await db.Songs
            .Where(s => s.IdSong == id)
            .ExecuteDeleteAsync(ct);

        return deleted == 0 ? TypedResults.NotFound() : TypedResults.NoContent();
    }

    // Ejecuta las validaciones DataAnnotations del DTO y agrupa los mensajes por campo.
    private static bool TryValidate(object dto, out Dictionary<string, string[]> errors)
    {
        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(dto, new ValidationContext(dto), results, validateAllProperties: true);

        errors = results
            .SelectMany(r => r.MemberNames.DefaultIfEmpty(string.Empty), (r, member) => new { member, r.ErrorMessage })
            .GroupBy(x => x.member)
            .ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage ?? "Valor no válido.").ToArray());

        return isValid;
    }
}
