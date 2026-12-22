using Serilog;
using Microsoft.EntityFrameworkCore;
using NeedfulThings.Infrastructure;
using NeedfulThings.Infrastructure.Repositories;
using Scalar.AspNetCore;
using NeedfulThings.Domain.Repositories;
using NeedfulThings.Application.Mappers;
using NeedfulThings.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSerilog((services, lc) =>
    lc.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Ajouter les Mappers au DI
builder.Services.AddSingleton<NeedfulThings.Application.Mappers.WeatherMapper>();
builder.Services.AddSingleton<SubjectMapper>();
builder.Services.AddSingleton<BookMapper>();
builder.Services.AddSingleton<AuthorMapper>();
builder.Services.AddSingleton<ClientMapper>();
builder.Services.AddSingleton<SellerMapper>();
builder.Services.AddSingleton<CaddyMapper>();
//Ajouter les service au DI
builder.Services.AddScoped<NeedfulThings.Application.Services.WeatherService>();
builder.Services.AddScoped<NeedfulThings.Application.Services.WeatherService>();
builder.Services.AddScoped<SubjectService>();
builder.Services.AddScoped<AuthorService>();
builder.Services.AddScoped<ClientService>();
builder.Services.AddScoped<SellerService>();
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<CaddyService>();
//Ajouter les repositories au DI
var connectionString = builder.Configuration.GetConnectionString("BdString");
builder.Services.AddDbContext<NeedfulThingsContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<IWeatherForecastRepository, WeatherForecastRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<ISellerRepository, SellerRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<ICaddyRepository, CaddyRepository>();

var app = builder.Build();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NeedfulThingsContext>();
    SeedData.Initialize(db);
}

app.UseSerilogRequestLogging();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
