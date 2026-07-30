using DefinitelyNotMega.Data;
using DefinitelyNotMega.Services;
using DefinitelyNotMega.Startup;
using DefinitelyNotMega.Storage;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("HyperionConnectionString");
builder.Services.AddDbContext<HyperionDbContext>(options => options.UseNpgsql(connectionString));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Custom Added Services
builder.Services.AddHostedService<OnStartupFileScanner>();
builder.Services.AddHttpClient();
builder.Services.AddHttpLogging(options => { });
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseHttpLogging();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();