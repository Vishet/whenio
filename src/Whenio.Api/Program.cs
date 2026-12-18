using Carter;
using MicroElements.AspNetCore.OpenApi.FluentValidation;
using Scalar.AspNetCore;
using SharedKernel.Application;
using Whenio.Api.Extensions;
using Whenio.Api.Infrastructure;
using Whenio.Application.Data;
using Whenio.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddExceptionHandler<GlobalExceptionHandler>()
    .AddProblemDetails();

builder.Services
    .AddApplication(typeof(IAppDbContext).Assembly)
    .AddInfrastructure(builder.Configuration);

builder.Services.AddFluentValidationRulesToOpenApi();

builder.Services.AddOpenApi(options =>
{
    options.AddFluentValidationRules();
});

builder.Services.AddCarter();

var app = builder.Build();

if(app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    await app.SetupDatabase();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapCarter();

app.Run();