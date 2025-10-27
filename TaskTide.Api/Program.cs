// <copyright file="Program.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>
using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using TaskTide.Application.Abstractions;
using TaskTide.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;
var keyBytes = Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!);
var signingKey = new SymmetricSecurityKey(keyBytes);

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

// Current user service (reads claims from HttpContext)
builder.Services.AddScoped(typeof(ICurrentUser), typeof(TaskTide.Api.Auth.CurrentUser));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = cfg["Jwt:Issuer"],
            ValidAudience = cfg["Jwt:Audience"],
            IssuerSigningKey = signingKey,
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddControllers(o =>
{
    o.Filters.Add<TaskTide.Api.Infrastructure.UnitOfWorkActionFilter>();
});

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<TaskTide.Api.Tasks.Validation.CreateTaskRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<TaskTide.Api.Auth.Validation.LoginRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<TaskTide.Api.Auth.Validation.RegisterRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<TaskTide.Api.Projects.Validation.UpdateProjectValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<TaskTide.Api.Projects.Validation.CreateProjectValidator>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TaskTide API",
        Version = "v1",
        Description = "TaskTide Web API for .NET 9 / React app",
        Contact = new OpenApiContact { Name = "TaskTide Team", Url = new Uri("https://github.com/NathanPearson/tasktide") },
    });
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
    });
    o.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
            },
            Array.Empty<string>()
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
    app.MapGet("/", () => Results.Redirect("http://localhost:5173/"));
}
else
{
    // PROD: serve the built UI from web/dist
    var webRoot = Path.Combine(builder.Environment.ContentRootPath, "..", "web", "dist");

    if (Directory.Exists(webRoot))
    {
        var provider = new PhysicalFileProvider(webRoot);

        // Serve index.html at "/"
        app.UseDefaultFiles(new DefaultFilesOptions
        {
            FileProvider = provider,
            DefaultFileNames = ["index.html"],
        });

        // Serve static assets (assets, css, js, images…)
        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = provider,
            RequestPath = "",
        });

        // SPA fallback: any non-API route goes to index.html
        app.MapFallbackToFile("index.html", new StaticFileOptions
        {
            FileProvider = provider,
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

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
