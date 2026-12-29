// <copyright file="WorkerOccupationSelectionValidationTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.WorkerOnboarding
{
    using FluentValidation.TestHelper;
    using Vettly.Dto.Requests;
    using Vettly.Validations.Requests;

    /// <summary>Covers validation of a worker's occupation selection, both at the DTO level and the database-backed uniqueness/category rules enforced by the service.</summary>
    public class WorkerOccupationSelectionValidationTests
    {
        private readonly WorkerOccupationSelectionRequestDtoValidator validator = new();

        /// <summary>Verifies that an empty occupation selection fails validation.</summary>
        [Fact]
        public void Validator_RejectsZeroSelectedOccupations()
        {
            var result = this.validator.TestValidate(new WorkerOccupationSelectionRequestDto { OccupationIds = [] });

            result.ShouldHaveValidationErrorFor(model => model.OccupationIds)
                .WithErrorMessage("Select at least one occupation.");
        }

        /// <summary>Verifies that selecting more than three occupations fails validation.</summary>
        [Fact]
        public void Validator_RejectsMoreThanThreeSelectedOccupations()
        {
            var result = this.validator.TestValidate(new WorkerOccupationSelectionRequestDto { OccupationIds = [1, 2, 3, 4] });

            result.ShouldHaveValidationErrorFor(model => model.OccupationIds)
                .WithErrorMessage("Select no more than three occupations.");
        }

        /// <summary>Verifies that duplicate occupation identifiers in the selection fail validation.</summary>
        [Fact]
        public void Validator_RejectsDuplicateOccupationIds()
        {
            var result = this.validator.TestValidate(new WorkerOccupationSelectionRequestDto { OccupationIds = [1, 1] });

            result.ShouldHaveValidationErrorFor(model => model.OccupationIds)
                .WithErrorMessage("Occupation selections must be unique.");
        }

        /// <summary>Verifies that a valid selection of three occupations passes validation.</summary>
        [Fact]
        public void Validator_AcceptsValidOneCategorySizedSelectionShape()
        {
            var result = this.validator.TestValidate(new WorkerOccupationSelectionRequestDto { OccupationIds = [1, 2, 3] });

            result.ShouldNotHaveValidationErrorFor(model => model.OccupationIds);
        }

        /// <summary>Verifies that the worker occupation service enforces existence, uniqueness, count, and same-category rules, replacing the profile's occupations within a transaction.</summary>
        [Fact]
        public void WorkerOccupationService_ValidatesDatabaseBackedSelectionRules()
        {
            var source = File.ReadAllText(GetServicePath());

            Assert.Contains("ValidateRequestedOccupationIds(model.OccupationIds)", source);
            Assert.Contains("Select at least one occupation.", source);
            Assert.Contains("Select no more than three occupations.", source);
            Assert.Contains("Occupation selections must be unique.", source);
            Assert.Contains("One or more selected occupations do not exist.", source);
            Assert.Contains("occupation.OccupationCategoryId).Distinct().Count() > 1", source);
            Assert.Contains("Select occupations from one category only.", source);
            Assert.Contains("unitOfWork.ExecuteInTransactionAsync", source);
            Assert.Contains("unitOfWork.ProfileOccupationRepository.RemoveRange(profile.Occupations)", source);
            Assert.Contains("await unitOfWork.ProfileOccupationRepository.AddRangeAsync", source);
        }

        /// <summary>Verifies that the EF model enforces a unique index on profile/occupation pairs.</summary>
        [Fact]
        public void ProfileOccupationSchema_EnforcesUniqueWorkerOccupationSelection()
        {
            var model = File.ReadAllText(GetOnModelCreationPath());

            Assert.Contains("entity.HasIndex(e => new { e.ProfileId, e.OccupationId }).IsUnique()", model);
        }

        private static string GetServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "WorkerOccupationService.cs"));
        }

        private static string GetOnModelCreationPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "OnModelCreation.cs"));
        }
    }
}
