using Microsoft.EntityFrameworkCore;
using ProductosApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Cadena de conexión a MySQL (definida en appsettings.json)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Registro del DbContext usando Pomelo (proveedor MySQL para EF Core)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Productos API",
        Version = "v1",
        Description = "API para el módulo de Productos usando ASP.NET Core, EF Core y MySQL"
    });
});

var app = builder.Build();

// Swagger habilitado siempre (útil para la demostración del examen)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Productos API v1");
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
