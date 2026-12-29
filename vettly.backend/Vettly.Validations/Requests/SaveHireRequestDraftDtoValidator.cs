// <copyright file="SaveHireRequestDraftDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests;

using FluentValidation;
using Vettly.Dto.Requests;

public class SaveHireRequestDraftDtoValidator : AbstractValidator<SaveHireRequestDraftDto>
{
    private static readonly string[] ValidSteps = ["core", "occupation-requirements", "vehicle-selector", "review"];

    public SaveHireRequestDraftDtoValidator()
    {
        this.RuleFor(x => x.WorkerProfileId)
            .NotEmpty()
            .Must(value => int.TryParse(value, out var id) && id > 0)
            .WithMessage("A valid worker profile ID is required.");

        this.RuleFor(x => x.CurrentStep)
            .NotEmpty()
            .Must(step => ValidSteps.Contains(step))
            .WithMessage($"CurrentStep must be one of: {string.Join(", ", ValidSteps)}.");

        this.RuleFor(x => x.DraftData)
            .Must(data => data.ValueKind != System.Text.Json.JsonValueKind.Undefined &&
                          data.ValueKind != System.Text.Json.JsonValueKind.Null)
            .WithMessage("DraftData is required.");

        this.RuleFor(x => x.ProfileOccupationId).GreaterThan(0).When(x => x.ProfileOccupationId.HasValue);
        this.RuleFor(x => x.OccupationCategoryId).GreaterThan(0).When(x => x.OccupationCategoryId.HasValue);
        this.RuleFor(x => x.OccupationSlug).MaximumLength(120).When(x => x.OccupationSlug != null);
    }
}
