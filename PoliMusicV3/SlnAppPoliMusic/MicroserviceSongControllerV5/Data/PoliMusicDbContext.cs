using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

// DbContext de la base BDD_PoliMusic. La tabla ya existe: no se usan migraciones.
public class PoliMusicDbContext(DbContextOptions<PoliMusicDbContext> options) : DbContext(options)
{
    // Conjunto de canciones (tabla TBL_SONG).
    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Mapeo de la entidad Song a la tabla existente TBL_SONG con Fluent API.
        modelBuilder.Entity<Song>(entity =>
        {
            // Nombre exacto de la tabla.
            entity.ToTable("TBL_SONG");

            // Clave primaria con el nombre exacto de la restricción.
            entity.HasKey(s => s.IdSong).HasName("PK_TBL_SONG");

            // ID_SONG: int IDENTITY(1,1), el valor lo genera la base al insertar.
            entity.Property(s => s.IdSong)
                .HasColumnName("ID_SONG")
                .HasColumnType("int")
                .ValueGeneratedOnAdd();

            // SONG_NAME: varchar(50) NOT NULL, sin Unicode.
            entity.Property(s => s.SongName)
                .HasColumnName("SONG_NAME")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired();

            // SONG_PATH: varchar(255) NOT NULL, sin Unicode.
            entity.Property(s => s.SongPath)
                .HasColumnName("SONG_PATH")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255)
                .IsUnicode(false)
                .IsRequired();

            // PLAYS: int NULL.
            entity.Property(s => s.Plays)
                .HasColumnName("PLAYS")
                .HasColumnType("int")
                .IsRequired(false);
        });
    }
}
