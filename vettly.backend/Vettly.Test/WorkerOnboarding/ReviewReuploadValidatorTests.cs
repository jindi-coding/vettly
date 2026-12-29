// <copyright file="ReviewReuploadValidatorTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.WorkerOnboarding
{
    using Vettly.Dto.Requests;
    using Vettly.Enums;
    using Vettly.Validations.Requests;

    /// <summary>Covers admin document and certification review validation, requiring a reason or note when a decision rejects or expires a submission.</summary>
    public class ReviewReuploadValidatorTests
    {
        /// <summary>Verifies that rejecting a document review without a reason fails validation.</summary>
        [Fact]
        public void DocumentReview_WhenRejectedWithoutReason_IsInvalid()
        {
            var validator = new AdminDocumentReviewRequestDtoValidator();

            var result = validator.Validate(new AdminDocumentReviewRequestDto
            {
                Decision = VerificationStatus.Rejected,
            });

            Assert.False(result.IsValid);
        }

        /// <summary>Verifies that marking a document review as expired without a note fails validation.</summary>
        [Fact]
        public void DocumentReview_WhenExpiredWithoutNote_IsInvalid()
        {
            var validator = new AdminDocumentReviewRequestDtoValidator();

            var result = validator.Validate(new AdminDocumentReviewRequestDto
            {
                Decision = VerificationStatus.Expired,
            });

            Assert.False(result.IsValid);
        }

        /// <summary>Verifies that rejecting a certification review without a reason or note fails validation.</summary>
        [Fact]
        public void CertificationReview_WhenRejectedWithoutReasonOrNote_IsInvalid()
        {
            var validator = new AdminCertificationReviewRequestDtoValidator();

            var result = validator.Validate(new AdminCertificationReviewRequestDto
            {
                Decision = "Rejected",
            });

            Assert.False(result.IsValid);
        }

        /// <summary>Verifies that marking a certification review as expired without a note fails validation.</summary>
        [Fact]
        public void CertificationReview_WhenExpiredWithoutNote_IsInvalid()
        {
            var validator = new AdminCertificationReviewRequestDtoValidator();

            var result = validator.Validate(new AdminCertificationReviewRequestDto
            {
                Decision = "Expired",
            });

            Assert.False(result.IsValid);
        }
    }
}
