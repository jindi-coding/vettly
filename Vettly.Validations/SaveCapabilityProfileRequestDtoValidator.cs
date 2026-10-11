// <copyright file="SaveCapabilityProfileRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    /// <summary>
    /// Validates a request to create or update a worker's technical capability profile.
    /// </summary>
    public class SaveCapabilityProfileRequestDtoValidator : AbstractValidator<SaveCapabilityProfileRequestDto>
    {
        private static readonly string[] AllowedExperienceLevels =
            ["junior", "intermediate", "senior", "masterArtisan"];

        private static readonly string[] AllowedWorkTypes =
            ["residential", "commercial", "industrial"];

        public SaveCapabilityProfileRequestDtoValidator()
        {
            this.RuleFor(x => x.OccupationSlug)
                .NotEmpty().WithMessage("Occupation slug is required.")
                .Matches(@"^[a-z0-9\-]+$").WithMessage("Occupation slug must be lowercase alphanumeric with hyphens.")
                .MaximumLength(100);

            this.RuleFor(x => x.YearsExperience)
                .InclusiveBetween(0, 60)
                .WithMessage("Years of experience must be between 0 and 60.");

            this.RuleFor(x => x.ExperienceLevel)
                .NotEmpty()
                .Must(l => AllowedExperienceLevels.Contains(l))
                .WithMessage("ExperienceLevel must be one of: junior, intermediate, senior, masterArtisan.");

            this.When(x => x.WorkTypes is { Count: > 0 }, () =>
            {
                this.RuleForEach(x => x.WorkTypes)
                    .Must(t => AllowedWorkTypes.Contains(t))
                    .WithMessage("Each work type must be one of: residential, commercial, industrial.");
            });
        }
    }
}
