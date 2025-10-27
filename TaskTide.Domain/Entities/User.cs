// <copyright file="User.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Domain.Entities;

public sealed class User
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public User(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email required", nameof(email));
        }

        Email = email.Trim().ToLowerInvariant();
    }

    public void SetPasswordHash(string hash) => PasswordHash = hash ?? throw new ArgumentNullException(nameof(hash));

    private User()
    {
    }
}
