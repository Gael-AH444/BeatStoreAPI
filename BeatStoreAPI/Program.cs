using BeatStoreAPI.Infrastructure;
using BeatStoreAPI.Repositories;
using BeatStoreAPI.Repositories.Interfaces;
using BeatStoreAPI.Services;
using BeatStoreAPI.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//*** INYECCION DE DEPENDENCIAS ***
//Singleton: Una sola instancia para toda la app - Ideal para configuraciones o cache
//Scope: Una nueva instancia para cada peticion HTTP - Ideal para servicios y repositorios
builder.Services.AddSingleton<DapperContext>();

//DI para beat
builder.Services.AddScoped<IBeatRepository, BeatRepository>();
builder.Services.AddScoped<IBeatService, BeatService>();

//DI para generos
builder.Services.AddScoped<IGenreRepository, GenereRepository>();
builder.Services.AddScoped<IGenreService, GenreService>();

//DI para licencias
builder.Services.AddScoped<ILicenseRepository, LicenseRepository>();
builder.Services.AddScoped<ILicenseService, LicenseServie>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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
