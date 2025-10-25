// <copyright file="Program.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using Serilog;
using TaskTide.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Logging
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithEnvironmentName()
    .Enrich.WithCorrelationId()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

// Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddInfrastructure();
builder.Services.AddControllers(o =>
{
    _ = o.Filters.Add<TaskTide.Api.Infrastructure.UnitOfWorkActionFilter>();
});

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<TaskTide.Api.Tasks.Dtos.CreateTaskRequest>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TaskTide API",
        Version = "v1",
        Description = "TaskTide Web API for .NET 9 / React app",
        Contact = new OpenApiContact
        {
            Name = "TaskTide Team",
            Url = new Uri("https://github.com/NathanPearson/tasktide"),
        },
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeAndSeedAsync();
}

// Pipeline
app.UseExceptionHandler("/error");
app.UseHttpsRedirection();

// Swagger
app.UseSwagger();
app.UseSwaggerUI(o => o.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskTide API v1"));

// Correlation id shim
app.Use((ctx, next) =>
{
    ctx.Items["CorrelationId"] = ctx.TraceIdentifier;
    return next();
});

// Endpoints
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

if (app.Environment.IsDevelopment())
{
    // DEV: send "/" to the Vite dev server
    _ = app.MapGet("/", () => Results.Redirect("http://localhost:5173/"));
}
else
{
    // PROD: serve the built UI from web/dist
    var webRoot = Path.Combine(builder.Environment.ContentRootPath, "..", "web", "dist");

    if (Directory.Exists(webRoot))
    {
        var provider = new PhysicalFileProvider(webRoot);

        // Serve index.html at "/"
        _ = app.UseDefaultFiles(new DefaultFilesOptions
        {
            FileProvider = provider,
            DefaultFileNames = ["index.html"],
        });

        // Serve static assets (assets, css, js, images…)
        _ = app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = provider,
            RequestPath = ""
        });

        // SPA fallback: any non-API route goes to index.html
        _ = app.MapFallbackToFile("index.html", new StaticFileOptions
        {
            FileProvider = provider
        });
    }
}

app.Map("/error", (HttpContext ctx) =>
{
    var feature = ctx.Features.Get<IExceptionHandlerFeature>();
    var problem = new ProblemDetails
    {
        Title = "An unexpected error occurred.",
        Status = StatusCodes.Status500InternalServerError,
        Detail = app.Environment.IsDevelopment() ? feature?.Error.ToString() : null,
    };
    return Results.Problem(problem);
});

app.MapControllers();
app.Run();
