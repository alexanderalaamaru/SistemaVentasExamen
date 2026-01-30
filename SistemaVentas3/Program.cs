using Microsoft.EntityFrameworkCore;
using AutoMapper;
using SistemaVentas3.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// --- Configurar CORS ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorDev",
        policy =>
        {
            policy.WithOrigins("https://localhost:7240") // Cambia al puerto donde corre tu Blazor
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(typeof(MappingProfile));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// --- Usar CORS ---
app.UseCors("AllowBlazorDev");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
