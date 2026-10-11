// <copyright file="WorkerSearchRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    /// <summary>
    /// Validates worker marketplace search criteria before query execution.
    /// </summary>
    public class WorkerSearchRequestDtoValidator : AbstractValidator<WorkerSearchRequestDto>
    {
        public WorkerSearchRequestDtoValidator()
        {
            this.RuleFor(x => x.Page).GreaterThan(0);
            this.RuleFor(x => x.PageNumber).GreaterThan(0);
            this.RuleFor(x => x.PageSize).InclusiveBetween(1, 50);
            this.RuleFor(x => x.OccupationId).GreaterThan(0).When(x => x.OccupationId.HasValue);
            this.RuleFor(x => x.ProvinceId).GreaterThan(0).When(x => x.ProvinceId.HasValue);
            this.RuleFor(x => x.OccupationCode).MaximumLength(50);
            this.RuleFor(x => x.Province).MaximumLength(100);
            this.RuleFor(x => x.City).MaximumLength(100);
            this.RuleFor(x => x.VerificationStatus)
                .Must(x => string.IsNullOrWhiteSpace(x) || new[] { "verified", "submitted", "underReview", "approved", "rejected", "expired", "revoked", "pending", "inReview" }.Contains(x, StringComparer.OrdinalIgnoreCase))
                .WithMessage("VerificationStatus is not valid.");
            this.RuleFor(x => x.MinYearsExperience).GreaterThanOrEqualTo(0).When(x => x.MinYearsExperience.HasValue);
            this.RuleFor(x => x.MinExperience).GreaterThanOrEqualTo(0).When(x => x.MinExperience.HasValue);
            this.RuleFor(x => x.MaxYearsExperience).GreaterThanOrEqualTo(0).When(x => x.MaxYearsExperience.HasValue);
            this.RuleFor(x => x.MaxExperience).GreaterThanOrEqualTo(0).When(x => x.MaxExperience.HasValue);
            this.RuleFor(x => x)
                .Must(HasValidExperienceRange)
                .WithMessage("Minimum experience cannot be greater than maximum experience.");
            this.RuleFor(x => x.MinDemandScore).InclusiveBetween(0, 100).When(x => x.MinDemandScore.HasValue);
            this.RuleFor(x => x.MaxDemandScore).InclusiveBetween(0, 100).When(x => x.MaxDemandScore.HasValue);
            this.RuleFor(x => x)
                .Must(x => !x.MinDemandScore.HasValue || !x.MaxDemandScore.HasValue || x.MinDemandScore <= x.MaxDemandScore)
                .WithMessage("Minimum demand score cannot be greater than maximum demand score.");
            this.RuleFor(x => x.SortBy)
                .Must(x => string.IsNullOrWhiteSpace(x) || new[] { "rank", "demandScore", "trustScore", "experience", "newest" }.Contains(x, StringComparer.OrdinalIgnoreCase))
                .WithMessage("SortBy must be rank, demandScore, trustScore, experience, or newest.");
            this.RuleFor(x => x.SortDirection)
                .Must(x => string.IsNullOrWhiteSpace(x) || new[] { "asc", "desc" }.Contains(x, StringComparer.OrdinalIgnoreCase))
                .WithMessage("SortDirection must be asc or desc.");
        }

        private static int? ResolveMinExperience(WorkerSearchRequestDto request)
        {
            return request.MinExperience ?? request.MinYearsExperience;
        }

        private static int? ResolveMaxExperience(WorkerSearchRequestDto request)
        {
            return request.MaxExperience ?? request.MaxYearsExperience;
        }

        private static bool HasValidExperienceRange(WorkerSearchRequestDto request)
        {
            var min = ResolveMinExperience(request);
            var max = ResolveMaxExperience(request);

            return !min.HasValue || !max.HasValue || min.Value <= max.Value;
        }
    }
}
