// <copyright file="CreateHireRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class CreateHireRequestDtoValidator : AbstractValidator<CreateHireRequestDto>
    {
        public CreateHireRequestDtoValidator()
        {
            this.RuleFor(x => x.WorkerProfileId)
                .NotEmpty()
                .Must(value => int.TryParse(value, out var id) && id > 0)
                .WithMessage("A valid worker profile id is required.");
            this.RuleFor(x => x.ProfileOccupationId).GreaterThan(0).When(x => x.ProfileOccupationId.HasValue);
            this.RuleFor(x => x.EmployerVehicleId).GreaterThan(0).When(x => x.EmployerVehicleId.HasValue);
            this.RuleFor(x => x.OfferedHourlyRate).GreaterThan(0).When(x => x.OfferedHourlyRate.HasValue);
            this.RuleFor(x => x.Role).NotEmpty().MaximumLength(120);
            this.RuleFor(x => x.Message).NotEmpty().MaximumLength(1000);
            this.RuleFor(x => x.WorkLocation).NotEmpty().MaximumLength(200);
            this.RuleFor(x => x.Duration).MaximumLength(120);
            this.RuleFor(x => x.BudgetRate).GreaterThan(0).When(x => x.BudgetRate.HasValue);
            this.RuleFor(x => x)
                .Must(x => x.ProposedStartDate.HasValue || x.StartDate.HasValue)
                .WithMessage("A start date is required.");
            this.RuleFor(x => x)
                .Must(x => x.ProposedEndDate.HasValue || x.EndDate.HasValue || !string.IsNullOrWhiteSpace(x.Duration))
                .WithMessage("Either an end date or duration is required.");
            this.RuleFor(x => x.ProposedEndDate)
                .GreaterThanOrEqualTo(x => x.ProposedStartDate)
                .When(x => x.ProposedStartDate.HasValue && x.ProposedEndDate.HasValue);
            this.RuleFor(x => x.EndDate)
                .GreaterThanOrEqualTo(x => x.StartDate)
                .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
        }
    }
}
