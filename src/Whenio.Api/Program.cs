using Carter;
using Scalar.AspNetCore;
using SharedKernel.Application;
using Whenio.Api.Extensions;
using Whenio.Api.Infrastructure;
using Whenio.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddExceptionHandler<GlobalExceptionHandler>()
    .AddProblemDetails();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddOpenApi();
builder.Services.AddCarter();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.ApplyMigrations();
}

app.UseExceptionHandler();
app.MapCarter();

app.Run();