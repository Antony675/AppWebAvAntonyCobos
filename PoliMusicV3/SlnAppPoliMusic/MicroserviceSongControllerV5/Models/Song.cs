namespace MicroserviceSongControllerV5.Models;

// Entidad que representa una fila de la tabla TBL_SONG.
// El mapeo a columnas se hace con Fluent API en PoliMusicDbContext.
public class Song
{
    // ID_SONG: clave primaria IDENTITY(1,1), la genera SQL Server.
    public int IdSong { get; set; }

    // SONG_NAME: varchar(50) NOT NULL.
    public string SongName { get; set; } = string.Empty;

    // SONG_PATH: varchar(255) NOT NULL.
    public string SongPath { get; set; } = string.Empty;

    // PLAYS: int NULL, por eso es int? (acepta nulos).
    public int? Plays { get; set; }
}
