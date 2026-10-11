// <copyright file="WorkerSelfieVerificationTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.VerifyNow
{
    using FluentValidation.TestHelper;
    using Vettly.Dto.Requests;
    using Vettly.Enums;
    using Vettly.Validations.Requests;

    /// <summary>Covers validation for the worker and subject selfie face-match requests, which are submitted as a
    /// separate operation from identity verification and carry their own base64 image size/format rules.</summary>
    public class WorkerSelfieVerificationTests
    {
        private const string SmallValidPayload = "aGVsbG8gd29ybGQ="; // "hello world"

        /// <summary>Verifies that a well-formed worker selfie request, with or without a data-URL prefix, passes validation.</summary>
        /// <param name="selfieBase64">The selfie payload to validate.</param>
        [Theory]
        [InlineData(SmallValidPayload)]
        [InlineData("data:image/jpeg;base64," + SmallValidPayload)]
        [InlineData("data:image/png;base64," + SmallValidPayload)]
        public void WorkerSelfieValidator_AcceptsValidPayload(string selfieBase64)
        {
            var validator = new VerifyWorkerSelfieRequestValidator();

            var result = validator.TestValidate(new VerifyWorkerSelfieRequest
            {
                ProfileId = 12,
                SelfieBase64 = selfieBase64,
            });

            result.ShouldNotHaveAnyValidationErrors();
        }

        /// <summary>Verifies that a missing profile identifier, missing payload, unsupported image type, or malformed base64 all fail validation.</summary>
        [Fact]
        public void WorkerSelfieValidator_RejectsInvalidRequests()
        {
            var validator = new VerifyWorkerSelfieRequestValidator();

            validator.TestValidate(new VerifyWorkerSelfieRequest { ProfileId = 0, SelfieBase64 = SmallValidPayload })
                .ShouldHaveValidationErrorFor(request => request.ProfileId);
            validator.TestValidate(new VerifyWorkerSelfieRequest { ProfileId = 1, SelfieBase64 = string.Empty })
                .ShouldHaveValidationErrorFor(request => request.SelfieBase64);
            validator.TestValidate(new VerifyWorkerSelfieRequest { ProfileId = 1, SelfieBase64 = "data:image/gif;base64," + SmallValidPayload })
                .ShouldHaveValidationErrorFor(request => request.SelfieBase64);
            validator.TestValidate(new VerifyWorkerSelfieRequest { ProfileId = 1, SelfieBase64 = "not-valid-base64!!" })
                .ShouldHaveValidationErrorFor(request => request.SelfieBase64);
        }

        /// <summary>Verifies that a decoded image larger than the VerifyNow 5MB limit is rejected.</summary>
        [Fact]
        public void WorkerSelfieValidator_RejectsImagesLargerThanFiveMegabytes()
        {
            var validator = new VerifyWorkerSelfieRequestValidator();
            var oversizedPayload = Convert.ToBase64String(new byte[(5 * 1024 * 1024) + 1]);

            var result = validator.TestValidate(new VerifyWorkerSelfieRequest
            {
                ProfileId = 1,
                SelfieBase64 = oversizedPayload,
            });

            result.ShouldHaveValidationErrorFor(request => request.SelfieBase64);
        }

        /// <summary>Verifies that the subject-based selfie request restricts SubjectType to Worker or EmployerIndividual, matching the identity request's authorization rules.</summary>
        [Fact]
        public void SubjectSelfieValidator_AllowsOnlyWorkerAndIndividualEmployer()
        {
            var validator = new VerifySubjectSelfieRequestValidator();

            var worker = validator.TestValidate(new VerifySubjectSelfieRequest
            {
                SubjectType = VerificationSubjectType.Worker,
                SubjectId = 12,
                SelfieBase64 = SmallValidPayload,
            });
            var company = validator.TestValidate(new VerifySubjectSelfieRequest
            {
                SubjectType = VerificationSubjectType.EmployerCompany,
                SubjectId = 7,
                SelfieBase64 = SmallValidPayload,
            });

            worker.ShouldNotHaveAnyValidationErrors();
            company.ShouldHaveValidationErrorFor(request => request.SubjectType);
        }
    }
}
