using Microsoft.EntityFrameworkCore;
using pets_system;
using MySql.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;
using System.Reflection;
using System.IO;
using pets_system.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

// Registrar los servicios personalizados
builder.Services.AddScoped<pets_system.Services.IPetService, pets_system.Services.PetService>();
builder.Services.AddScoped<pets_system.Services.IOwnerService, pets_system.Services.OwnerService>();
builder.Services.AddScoped<pets_system.Services.IVeterinarianService, pets_system.Services.VeterinarianService>();

// Configurar DbContext con proveedor según configuración
var provider = builder.Configuration.GetValue<string>("Database:Provider") ?? "MySQL";
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (provider.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
    {
        options.UseInMemoryDatabase("PetsDb");
    }
    else
    {
        options.UseMySQL(connectionString);
    }
});

var app = builder.Build();

// Configurar el middleware de manejo de excepciones
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
