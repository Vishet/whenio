using Carter;
using Microsoft.AspNetCore.HttpOverrides;
using MicroElements.AspNetCore.OpenApi.FluentValidation;
using Scalar.AspNetCore;
using SharedKernel.Application;
using Whenio.Api.Extensions;
using Whenio.Api.Infrastructure;
using Whenio.Application.Data;
using Whenio.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownIPNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddCorsPolicy(builder.Configuration);
builder.Services.AddApiHealthChecks();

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

app.UseForwardedHeaders();

if(app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    await app.SetupDatabase();
}

app.UseCorsPolicy();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapApiHealthChecks();
app.MapCarter();

app.Run();