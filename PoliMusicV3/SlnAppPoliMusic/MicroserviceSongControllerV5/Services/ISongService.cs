using MicroserviceSongControllerV5.DTOs;

namespace MicroserviceSongControllerV5.Services;

// Contrato de la lógica de canciones. El controlador depende de esta interfaz,
// no de la implementación, y la recibe por inyección de dependencias.
public interface ISongService
{
    // Devuelve todas las canciones.
    Task<IReadOnlyList<SongDto>> GetAllAsync(CancellationToken ct = default);

    // Devuelve una canción, o null si no existe.
    Task<SongDto?> GetByIdAsync(int id, CancellationToken ct = default);

    // Crea una canción y la devuelve con el ID que asignó SQL Server.
    Task<SongDto> CreateAsync(SongCreateDto input, CancellationToken ct = default);

    // Actualiza una canción. Devuelve false si no existe.
    Task<bool> UpdateAsync(int id, SongUpdateDto input, CancellationToken ct = default);

    // Elimina una canción. Devuelve false si no existe.
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
