using APISisetmaLegado.Context;
using APISisetmaLegado.Repositories;
using APISisetmaLegado.Repositories.Interfaces;
using APISisetmaLegado.Services;
using APISisetmaLegado.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DataBase")));




builder.Services.AddScoped<IRegistroService, RegistroService>();
builder.Services.AddScoped<IExameService, ExameService>();

builder.Services.AddScoped<IRegistroRepository, RegistroRepository>();
builder.Services.AddScoped<IExameRepository, ExameRepository>();



builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API de Patologia",
        Version = "v1",
        Description = "API RESTful para integração de módulos laboratoriais de patologia"
    });
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API de Patologia v1");
        c.RoutePrefix = string.Empty; // Abre direto na raiz
    });
}



app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
