using Consumer;
using Consumer.Models;
using IronApi.Repository;
using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString =
    builder.Configuration.GetConnectionString("MySqlDatabase");



builder.Services.AddDbContext<IronGridApplication>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<IAssets, RepositoryAssets>();
builder.Services.AddScoped<IUnits, RepositoryUnits>();

builder.Services.AddScoped<IAssetsLIve, RepositoryLiveAssets>();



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
