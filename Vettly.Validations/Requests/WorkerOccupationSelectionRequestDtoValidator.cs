// <copyright file="WorkerOccupationSelectionRequestDtoValidator.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Validations.Requests
{
    using FluentValidation;
    using Vettly.Dto.Requests;

    public class WorkerOccupationSelectionRequestDtoValidator : AbstractValidator<WorkerOccupationSelectionRequestDto>
    {
        public WorkerOccupationSelectionRequestDtoValidator()
        {
            this.RuleFor(x => x.OccupationIds)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("Select at least one occupation.")
                .NotEmpty()
                .WithMessage("Select at least one occupation.")
                .Must(ids => ids.Count <= 3)
                .WithMessage("Select no more than three occupations.")
                .Must(ids => ids.Count == ids.Distinct().Count())
                .WithMessage("Occupation selections must be unique.");

            this.RuleForEach(x => x.OccupationIds).GreaterThan(0);
        }
    }
}
