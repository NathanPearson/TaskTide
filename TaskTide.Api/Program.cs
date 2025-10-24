// <copyright file="Program.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

using Microsoft.OpenApi.Models;
using TaskTide.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure();
builder.Services.AddControllers();

// OpenAPI / Swagger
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

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskTide API v1");
});

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapControllers();

app.Run();
