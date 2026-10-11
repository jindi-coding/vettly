// <copyright file="EmployerWorkerSearchTests.cs" company="Vettly Powered by Jindi Holdings">
// Copyright (c) Vettly Powered by Jindi Holdings. All rights reserved.
// </copyright>

namespace Vettly.Test.EmployerWorkerSearch
{
    using Vettly.Dto.Requests;
    using Vettly.Entities;
    using Vettly.Entities.Account;
    using Vettly.Enums;
    using Vettly.Service;
    using Vettly.Validations.Requests;

    /// <summary>Covers the employer worker-search API surface: routing, request validation, private-data masking, response DTO shape, repository filtering, and province lookups.</summary>
    public class EmployerWorkerSearchTests
    {
        /// <summary>Verifies that the employer controller's worker search route is protected by the employer-only policy.</summary>
        [Fact]
        public void EmployerController_WorkerSearchRoute_IsEmployerProtected()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetEmployerControllerPath());

            Assert.Contains("EmployerWorkerSearch = \"workers/search\"", routeConstants);
            Assert.Contains("[Authorize(Policy = AuthPolicyConstants.EmployerAccountOnly)]", controller);
            Assert.Contains("[HttpGet(RouteConstants.EmployerWorkerSearch)]", controller);
            Assert.Contains("Task<IActionResult> SearchWorkers([FromQuery] WorkerSearchRequestDto request, CancellationToken cancellationToken)", controller);
        }

        /// <summary>Verifies that the worker search request validator flags invalid paging, out-of-range experience filters, and unrecognized sort options.</summary>
        [Fact]
        public void WorkerSearchRequestDtoValidator_ValidatesPagingSortingAndRanges()
        {
            var validator = new WorkerSearchRequestDtoValidator();
            var request = new WorkerSearchRequestDto
            {
                Page = 0,
                PageSize = 51,
                MinExperience = 5,
                MaxExperience = 2,
                SortBy = "name",
                SortDirection = "sideways",
            };

            var result = validator.Validate(request);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(WorkerSearchRequestDto.Page));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(WorkerSearchRequestDto.PageSize));
            Assert.Contains(result.Errors, error => error.ErrorMessage.Contains("Minimum experience"));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(WorkerSearchRequestDto.SortBy));
            Assert.Contains(result.Errors, error => error.PropertyName == nameof(WorkerSearchRequestDto.SortDirection));
        }

        /// <summary>Verifies that the worker search service uses the employer's active unlocks to decide whether to reveal a worker's name and contact details.</summary>
        [Fact]
        public void WorkerSearchService_UsesUnlocksForPrivateDataMasking()
        {
            var source = File.ReadAllText(GetWorkerSearchServicePath());

            Assert.Contains("GetActiveUnlocks", source);
            Assert.Contains("unlock.CreatedUser == employerUserId", source);
            Assert.Contains("DisplayName = isUnlocked ? fullName : string.Empty", source);
            Assert.Contains("Email = string.Empty", source);
            Assert.Contains("PhoneNumber = string.Empty", source);
            Assert.Contains("MaskedName = MaskName", source);
            Assert.Contains("IsUnlocked = isUnlocked", source);
        }

        /// <summary>Verifies that the worker search result and summary DTOs expose the paginated fields the frontend expects.</summary>
        [Fact]
        public void WorkerSearchResultDto_ExposesFrontendPagedShape()
        {
            var dto = File.ReadAllText(GetDtoPath("WorkerSearchResultDto.cs"));
            var summary = File.ReadAllText(GetDtoPath("WorkerSummaryDto.cs"));

            Assert.Contains("IReadOnlyList<WorkerSummaryDto> Data", dto);
            Assert.Contains("public int Page", dto);
            Assert.Contains("public int Total", dto);
            Assert.Contains("public string Id", summary);
            Assert.Contains("public string MaskedName", summary);
            Assert.Contains("public string PrimaryOccupation", summary);
            Assert.Contains("public decimal TrustScore", summary);
            Assert.Contains("public bool IsUnlocked", summary);
        }

        /// <summary>Verifies that the profile repository applies the search, location, occupation, verification, and experience filters along with sorting and pagination.</summary>
        [Fact]
        public void ProfileRepository_AppliesSearchFiltersSortingAndPagination()
        {
            var source = File.ReadAllText(GetProfileRepositoryPath());

            Assert.Contains("request.Search", source);
            Assert.Contains("request.OccupationId", source);
            Assert.Contains("request.Province", source);
            Assert.Contains("request.City", source);
            Assert.Contains("request.VerificationStatusFilter", source);
            Assert.Contains("request.MaxExperience ?? request.MaxYearsExperience", source);
            Assert.Contains("trustscore", source);
            Assert.Contains("Skip((pageNumber - 1) * pageSize)", source);
        }

        /// <summary>Verifies that the province lookup is registered on the DbContext, seeded with expected provinces, and exposed via a routed endpoint.</summary>
        [Fact]
        public void ProvinceLookup_IsRegisteredSeededAndRouted()
        {
            var routeConstants = File.ReadAllText(GetRouteConstantsPath());
            var controller = File.ReadAllText(GetLookupsControllerPath());
            var seeder = File.ReadAllText(GetProvinceSeederPath());
            var context = File.ReadAllText(GetDbContextPath());

            Assert.Contains("LookupProvinces = \"provinces\"", routeConstants);
            Assert.Contains("[HttpGet(RouteConstants.LookupProvinces)]", controller);
            Assert.Contains("GetProvinces([FromQuery] int? countryId, CancellationToken cancellationToken)", controller);
            Assert.Contains("Gauteng", seeder);
            Assert.Contains("Western Cape", seeder);
            Assert.Contains("DbSet<ProvinceEntity> Provinces", context);
        }

        private static string GetRouteConstantsPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Utilities", "RouteConstants.cs"));
        }

        private static string GetEmployerControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "EmployerController.cs"));
        }

        private static string GetLookupsControllerPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Web", "Controllers", "LookupsController.cs"));
        }

        private static string GetWorkerSearchServicePath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Service", "WorkerSearchService.cs"));
        }

        private static string GetProfileRepositoryPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Repository", "WorkerProfileRepository.cs"));
        }

        private static string GetDtoPath(string fileName)
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Dto", "Response", fileName));
        }

        private static string GetProvinceSeederPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "Extension", "ProvinceSeeder.cs"));
        }

        private static string GetDbContextPath()
        {
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Vettly.Data", "Context", "VettlyContext.cs"));
        }
    }
}
