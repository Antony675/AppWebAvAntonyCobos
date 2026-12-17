using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.DTOs;

// DTO de salida: lo que la API devuelve al cliente.
public record SongDto(int IdSong, string SongName, string SongPath, int? Plays);

// DTO para crear una canción. No incluye ID_SONG porque lo genera SQL Server.
// [ApiController] valida estas anotaciones y responde 400 automáticamente si fallan.
public class SongCreateDto
{
    // [Required] rechaza null, cadena vacía y solo espacios en blanco.
    [Required(ErrorMessage = "SongName es obligatorio y no puede estar vacío.")]
    [StringLength(50, ErrorMessage = "SongName no puede tener más de 50 caracteres.")]
    public string SongName { get; set; } = string.Empty;

    [Required(ErrorMessage = "SongPath es obligatorio y no puede estar vacío.")]
    [StringLength(255, ErrorMessage = "SongPath no puede tener más de 255 caracteres.")]
    public string SongPath { get; set; } = string.Empty;

    // Opcional porque la columna PLAYS acepta nulos.
    [Range(0, int.MaxValue, ErrorMessage = "Plays no puede ser negativo.")]
    public int? Plays { get; set; }
}

// DTO para actualizar una canción. El ID viaja en la ruta, no en el cuerpo.
public class SongUpdateDto
{
    [Required(ErrorMessage = "SongName es obligatorio y no puede estar vacío.")]
    [StringLength(50, ErrorMessage = "SongName no puede tener más de 50 caracteres.")]
    public string SongName { get; set; } = string.Empty;

    [Required(ErrorMessage = "SongPath es obligatorio y no puede estar vacío.")]
    [StringLength(255, ErrorMessage = "SongPath no puede tener más de 255 caracteres.")]
    public string SongPath { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Plays no puede ser negativo.")]
    public int? Plays { get; set; }
}
