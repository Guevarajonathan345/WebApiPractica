using Microsoft.EntityFrameworkCore;
using WebApiPractica.Models;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//inyeccion dependencia string 
builder.Services.AddDbContext<equiposContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("equiposDbConnection"),
         sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,              // cuántos reintentos
            maxRetryDelay: TimeSpan.FromSeconds(30), // tiempo máximo entre intentos
            errorNumbersToAdd: null))
    );

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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
