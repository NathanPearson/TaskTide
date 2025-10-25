// <copyright file="CreateTaskRequestValidator.cs" company="TaskTide">
// Copyright (c) TaskTide. All rights reserved.
// </copyright>

namespace TaskTide.Api.Tasks.Validation;

using FluentValidation;
using TaskTide.Api.Tasks.Dtos;

public sealed class CreateTaskRequestValidator : AbstractValidator<CreateTaskRequest>
{
    public CreateTaskRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.DueUtc)
            .Must(d => d is null || d.Value.Kind == DateTimeKind.Utc)
            .WithMessage("dueUtc must be UTC or null");
    }
}
