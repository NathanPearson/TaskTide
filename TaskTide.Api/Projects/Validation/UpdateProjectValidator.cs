// <copyright file="UpdateProjectValidator.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Projects.Validation;

using FluentValidation;
using TaskTide.Api.Projects.Dtos;

public sealed class UpdateProjectValidator : AbstractValidator<UpdateProjectRequest>
{
    public UpdateProjectValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Color).MaximumLength(16);
    }
}
