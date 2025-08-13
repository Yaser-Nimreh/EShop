using Application;
using Presentation;
using Web.Api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddApplication(builder.Configuration)
    .AddPresentation()
    .AddWebApi(builder.Host);

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseWebApi(app.Environment);

app.UsePresentation();

app.UseHttpsRedirection();

app.UseRouting();

await app.RunAsync();