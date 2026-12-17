using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registro del DbContext con SQL Server. La cadena se lee de appsettings.json
// (sección ConnectionStrings); no se escribe en el código.
var connectionString = builder.Configuration.GetConnectionString("BDD_PoliMusicConnectionString")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'BDD_PoliMusicConnectionString' en la configuración.");

builder.Services.AddDbContext<PoliMusicDbContext>(options =>
    options.UseSqlServer(connectionString));

// Servicios de Swagger: AddEndpointsApiExplorer descubre los endpoints de Minimal API
// y AddSwaggerGen genera el documento OpenAPI que muestra Swagger UI.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "MicroserviceSongV5",
        Version = "v1",
        Description = "API REST (Minimal API) para el CRUD de canciones de la tabla TBL_SONG."
    });
});

// Respuestas de error en formato ProblemDetails (RFC 7807).
builder.Services.AddProblemDetails();

var app = builder.Build();

// Swagger solo en el entorno de desarrollo.
if (app.Environment.IsDevelopment())
{
    // Expone el JSON en /swagger/v1/swagger.json.
    app.UseSwagger();
    // Interfaz web en /swagger.
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongV5 v1");
    });
}

app.UseHttpsRedirection();

// Registro de los endpoints CRUD (definidos en Endpoints/SongEndpoints.cs).
app.MapSongEndpoints();

app.Run();
