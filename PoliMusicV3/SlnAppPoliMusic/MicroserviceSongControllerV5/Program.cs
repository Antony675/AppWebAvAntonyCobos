using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registro de los controladores (SongsController).
builder.Services.AddControllers();

// URLs generadas en minúsculas: [controller] produce /api/songs en lugar de /api/Songs
// (afecta la cabecera Location de CreatedAtAction y las rutas que muestra Swagger).
builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Registro del DbContext con SQL Server. La cadena se lee de appsettings.json
// (sección ConnectionStrings); no se escribe en el código.
var connectionString = builder.Configuration.GetConnectionString("BDD_PoliMusicConnectionString")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'BDD_PoliMusicConnectionString' en la configuración.");

builder.Services.AddDbContext<PoliMusicDbContext>(options =>
    options.UseSqlServer(connectionString));

// Registro del servicio en el contenedor de inyección de dependencias.
// Scoped: una instancia por petición HTTP, igual que el DbContext que usa.
builder.Services.AddScoped<ISongService, SongService>();

// Servicios de Swagger: AddEndpointsApiExplorer expone los metadatos de las acciones
// y AddSwaggerGen genera el documento OpenAPI que muestra Swagger UI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "MicroserviceSongControllerV5",
        Version = "v1",
        Description = "API REST con controladores para el CRUD de canciones de la tabla TBL_SONG."
    });
});

var app = builder.Build();

// Swagger solo en el entorno de desarrollo.
if (app.Environment.IsDevelopment())
{
    // Expone el JSON en /swagger/v1/swagger.json.
    app.UseSwagger();
    // Interfaz web en /swagger.
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongControllerV5 v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Enruta las peticiones a los controladores según sus atributos [Route].
app.MapControllers();

app.Run();
