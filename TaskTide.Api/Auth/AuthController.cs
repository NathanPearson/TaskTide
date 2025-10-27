// <copyright file="AuthController.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Auth;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using TaskTide.Api.Auth.Dtos;
using TaskTide.Application.Abstractions;
using TaskTide.Domain.Entities;

[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public sealed class AuthController : ControllerBase
{
    private readonly IUserRepository users;
    private readonly IConfiguration cfg;

    public AuthController(IUserRepository users, IConfiguration cfg)
    {
        this.users = users;
        this.cfg = cfg;
    }

    // POST /api/auth/register
    [HttpPost("register")]
    public async Task<ActionResult<TokenResponse>> Register([FromBody] RegisterRequest req, CancellationToken ct)
    {
        var email = req.Email.Trim().ToLowerInvariant();

        var existing = await users.GetByEmailAsync(email, ct);
        if (existing is not null)
        {
            return Conflict("Email is already registered.");
        }

        var user = new User(email);
        user.SetPasswordHash(BCrypt.Net.BCrypt.HashPassword(req.Password));

        await users.AddAsync(user, ct);
        await users.SaveChangesAsync(ct);

        return Ok(new TokenResponse(IssueToken(user)));
    }

    // POST /api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login([FromBody] LoginRequest req, CancellationToken ct)
    {
        var email = req.Email.Trim().ToLowerInvariant();
        var user = await users.GetByEmailAsync(email, ct);
        if (user is null)
        {
            return Unauthorized();
        }

        if (!BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
        {
            return Unauthorized();
        }

        return Ok(new TokenResponse(IssueToken(user)));
    }

    private string IssueToken(User u)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cfg["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
        new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
        new Claim(ClaimTypes.Email, u.Email),
        };

        var jwt = new JwtSecurityToken(
            issuer: cfg["Jwt:Issuer"],
            audience: cfg["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}
