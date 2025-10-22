// <copyright file="Program.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

var builder = WebApplication.CreateBuilder(args);

// OpenAPI/Swagger (scaffold only)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Dev-time Swagger UI (safe in scaffold)
app.UseSwagger();
app.UseSwaggerUI();

// Simple health endpoint
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
