// <copyright file="RegisterRequestValidator.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Auth.Validation;

using FluentValidation;
using TaskTide.Api.Auth.Dtos;

public sealed class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(6)
            .MaximumLength(128);
    }
}
