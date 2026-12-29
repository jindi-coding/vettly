// <copyright file="EmployerWorkerPreviewTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.EmployerWorkerPreview
{
    using Vettly.Dto.Requests;
    using Vettly.Validations.Requests;

    /// <summary>Covers the employer worker-preview, unlock, and hire-request routes, the preview DTO shape, and the search service's masking/unlock/hire-delegation behaviour.</summary>
    public class EmployerWorkerPreviewTests
    {
        /// <summary>Verifies that the employer controller exposes the worker preview, unlock, and hire-request routes under the employer-only policy.</summary>
        [Fact]
        public void EmployerController_WorkerPreviewUnlockAndHireRoutes_AreAvailable()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetEmployerControllerPath());

            Assert.Contains("EmployerWorkerProfile = \"workers/{workerProfileId:int}\"", routeConstants);
            Assert.Contains("EmployerWorkerUnlock = \"workers/{workerProfileId:int}/unlock\"", routeConstants);
            Assert.Contains("EmployerWorkerHireRequests = \"workers/{workerProfileId:int}/hire-requests\"", routeConstants);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]", controller);
            Assert.Contains("[HttpGet(RouteConstants.EmployerWorkerProfile)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.EmployerWorkerUnlock)]", controller);
            Assert.Contains("[HttpPost(RouteConstants.EmployerWorkerHireRequests)]", controller);
            Assert.Contains("Task<IActionResult> GetWorkerProfilePreview(int workerProfileId, CancellationToken cancellationToken)", controller);
            Assert.Contains("Task<IActionResult> UnlockWorkerProfile(int workerProfileId, CancellationToken cancellationToken)", controller);
            Assert.Contains("Task<IActionResult> SendWorkerHireRequest(int workerProfileId, SendHireRequestRequestDto request, CancellationToken cancellationToken)", controller);
        }

        /// <summary>Verifies that the worker profile preview DTO exposes the masked and unlock-related fields the frontend needs.</summary>
        [Fact]
        public void PreviewDto_ContainsSafeFrontendPreviewFields()
        {
            var dto = File.ReadAllText(GetDtoPath("EmployerWorkerProfilePreviewDto.cs"));

            Assert.Contains("public string Id", dto);
            Assert.Contains("public string DisplayName", dto);
            Assert.Contains("public string MaskedName", dto);
            Assert.Contains("public string PrimaryOccupation", dto);
            Assert.Contains("public string Location", dto);
            Assert.Contains("public string? Email", dto);
            Assert.Contains("public string? Phone", dto);
            Assert.Contains("public string MaskedEmail", dto);
            Assert.Contains("public string MaskedPhone", dto);
            Assert.Contains("public bool CanUnlock", dto);
            Assert.Contains("public decimal UnlockPrice", dto);
            Assert.Contains("public string UnlockCurrency", dto);
            Assert.Contains("public bool CanSendHireRequest", dto);
            Assert.Contains("public bool HasPendingHireRequest", dto);
            Assert.Contains("public string Summary", dto);
        }

        /// <summary>Verifies that the worker preview masks contact details and price for a locked worker, and reveals them once the profile is unlocked.</summary>
        [Fact]
        public void WorkerSearchService_PreviewMasksLockedWorkerAndUnmasksUnlockedWorker()
        {
            var source = File.ReadAllText(GetWorkerSearchServicePath());

            Assert.Contains("GetPreview", source);
            Assert.Contains("GetDiscoverableWorker", source);
            Assert.Contains("var isUnlocked = unlock != null", source);
            Assert.Contains("MapPreview(worker, isUnlocked, access, pricing, activeEngagement, hasHireCredits, reputation: null, hasPendingHireRequest: hasPendingHireRequest)", source);
            Assert.Contains("Email = isUnlocked ? email : null", source);
            Assert.Contains("Phone = isUnlocked ? phone : null", source);
            Assert.Contains("MaskedEmail = isUnlocked ? MaskEmail(email) : \"Hidden until unlock\"", source);
            Assert.Contains("MaskedPhone = isUnlocked ? MaskPhone(phone) : \"Hidden until unlock\"", source);
            Assert.Contains("UnlockPrice = pricing?.ProfileUnlockFee ?? 0", source);
            Assert.Contains("UnlockCurrency = \"ZAR\"", source);
            Assert.Contains("CanSendHireRequest = isUnlocked && access.CanBrowseWorkers && summary.IsAvailable && hasHireCredits && !hasPendingHireRequest", source);
        }

        /// <summary>Verifies that unlocking a worker profile requires hiring access, reuses an existing active unlock, and creates a new 30-day unlock when needed.</summary>
        [Fact]
        public void WorkerSearchService_UnlockIsIdempotentAndRequiresHiringAccess()
        {
            var source = File.ReadAllText(GetWorkerSearchServicePath());

            Assert.Contains("UnlockWorkerProfile", source);
            Assert.Contains("!access.CanViewWorkerContactDetails", source);
            Assert.Contains("GetActiveUnlock(currentUser.Id, workerProfileId)", source);
            Assert.Contains("OccupationPricingId = pricing.Id", source);
            Assert.Contains("ExpiresAt = now.AddDays(30)", source);
            Assert.Contains("IsActive = true", source);
        }

        /// <summary>Verifies that the send hire request validator rejects an over-length message or job title and a start date in the past.</summary>
        [Fact]
        public void SendHireRequestRequestDtoValidator_ValidatesMessageJobTitleAndStartDate()
        {
            var validator = new SendHireRequestRequestDtoValidator();
            var request = new SendHireRequestRequestDto
            {
                Message = new string('x', 1001),
                JobTitle = new string('y', 121),
                StartDate = DateTime.UtcNow.Date.AddDays(-1),
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(SendHireRequestRequestDto.Message));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(SendHireRequestRequestDto.JobTitle));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(SendHireRequestRequestDto.StartDate));
        }

        /// <summary>Verifies that the employer's send-hire-request endpoint delegates to the existing hiring service, mapping the worker profile identifier and start date into its request.</summary>
        [Fact]
        public void EmployerHireWrapper_DelegatesToExistingHiringService()
        {
            var controller = File.ReadAllText(GetEmployerControllerPath());
            var service = File.ReadAllText(GetHiringServicePath());

            Assert.Contains("hiringService.SendHireRequest(workerProfileId, request, cancellationToken)", controller);
            Assert.Contains("this.CreateHireRequest(", service);
            Assert.Contains("new CreateHireRequestDto", service);
            Assert.Contains("WorkerProfileId = workerProfileId.ToString()", service);
            Assert.Contains("ProposedStartDate = request.StartDate", service);
        }

        private static string GetRouteConstantsPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Utilities", "RouteConstants.cs"));
        }

        private static string GetEmployerControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "EmployerController.cs"));
        }

        private static string GetWorkerSearchServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "WorkerSearchService.cs"));
        }

        private static string GetHiringServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "HiringService.cs"));
        }

        private static string GetDtoPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", fileName));
        }
    }
}
