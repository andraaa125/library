using api;
using efscaffold;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

var appOptions = builder.Services.AddAppOptions(builder.Configuration);

builder.Services.AddDbContext<MyDbContext>(conf =>
{
    conf.UseNpgsql(appOptions.dbConnectionString);
});

var app = builder.Build();

app.MapGet("/", ([FromServices] IOptionsMonitor<AppOptions> optionsMonitor) =>
{
    // Your endpoint logic here
    return Results.Ok("Hello World");
});

app.Run();