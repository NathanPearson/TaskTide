// <copyright file="LoginRequest.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Auth.Dtos;

public sealed record LoginRequest(string Email, string Password);
