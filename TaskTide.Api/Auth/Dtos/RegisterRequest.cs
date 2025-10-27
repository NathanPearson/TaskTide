// <copyright file="RegisterRequest.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Auth.Dtos;

public sealed record RegisterRequest(string Email, string Password);
