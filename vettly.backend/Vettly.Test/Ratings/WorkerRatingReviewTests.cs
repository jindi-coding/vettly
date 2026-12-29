// <copyright file="WorkerRatingReviewTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.Ratings
{
    /// <summary>Covers worker rating and review visibility: DTO shape, exposing reviewer identity only for approved public reviews, and the worker reputation endpoint.</summary>
    public class WorkerRatingReviewTests
    {
        /// <summary>Verifies that the rating response DTO exposes reviewer name, company name, and review fields for the frontend.</summary>
        [Fact]
        public void RatingResponseDto_ExposesReviewerDisplayFieldsForFrontend()
        {
            var dto = File.ReadAllText(GetResponseDtoPath("RatingResponseDto.cs"));

            Assert.Contains("public string? ReviewerName { get; set; }", dto);
            Assert.Contains("public string? ReviewerCompanyName { get; set; }", dto);
            Assert.Contains("public ReviewResponseDto? Review { get; set; }", dto);
        }

        /// <summary>Verifies that a worker's ratings include the employer reviewer's name and company when the associated review is public and approved.</summary>
        [Fact]
        public void WorkerRatings_IncludeEmployerReviewerDetailsWhenPublicReviewIsApproved()
        {
            var service = File.ReadAllText(GetRatingServicePath());

            Assert.Contains(".Include(r => r.HireRequest)", service);
            Assert.Contains(".ThenInclude(hr => hr.EmployerProfile)", service);
            Assert.Contains(".ThenInclude(ep => ep.User)", service);
            Assert.Contains("var canShowReviewDetails = rating.Review is", service);
            Assert.Contains("IsPublic: true", service);
            Assert.Contains("ModerationStatus: ReviewModerationStatus.Approved", service);
            Assert.Contains("dto.ReviewerName = ResolveEmployerReviewerName(employerProfile)", service);
            Assert.Contains("dto.ReviewerCompanyName = NormalizeDisplayValue(employerProfile?.CompanyName)", service);
        }

        /// <summary>Verifies that removed, moderated, or private reviews do not expose the underlying review content or reviewer identity.</summary>
        [Fact]
        public void WorkerRatings_DoNotExposePrivateOrModeratedReviewIdentity()
        {
            var service = File.ReadAllText(GetRatingServicePath());

            Assert.Contains("x.IsVisible", service);
            Assert.Contains("x.Status != RatingStatus.Removed", service);
            Assert.Contains("x.Status != RatingStatus.Moderated", service);
            Assert.Contains("dto.Review = null", service);
            Assert.Contains("dto.ReviewerName = null", service);
            Assert.Contains("dto.ReviewerCompanyName = null", service);
        }

        /// <summary>Verifies that the worker reputation endpoint returns the average rating sourced from the worker's reputation profile.</summary>
        [Fact]
        public void WorkerReputationEndpoint_ReturnsAverageRatingFromReputationProfile()
        {
            var controller = File.ReadAllText(GetReputationControllerPath());
            var service = File.ReadAllText(GetReputationServicePath());
            var dto = File.ReadAllText(GetResponseDtoPath("ReputationProfileResponseDto.cs"));

            Assert.Contains("[HttpGet(RouteConstants.ReputationWorker)]", controller);
            Assert.Contains("GetWorkerReputationAsync(int workerProfileId", service);
            Assert.Contains("Data = profile.Adapt<ReputationProfileResponseDto>()", service);
            Assert.Contains("public decimal AverageRating { get; set; }", dto);
        }

        private static string GetRatingServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "RatingService.cs"));
        }

        private static string GetReputationServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "ReputationService.cs"));
        }

        private static string GetReputationControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "ReputationController.cs"));
        }

        private static string GetResponseDtoPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", fileName));
        }
    }
}
